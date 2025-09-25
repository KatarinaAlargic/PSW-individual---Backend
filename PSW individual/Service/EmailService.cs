using PSW_individual.Model;
using PSW_individual.Service;
using static System.Net.Mime.MediaTypeNames;
using System.Net.Mime;
using MailKit.Security;
using Microsoft.AspNetCore.Identity;
using MimeKit;
using PSW_individual.Repository;
using PSW_individual.Service.Interface;
using PSW_individual.DTO;
using System.IO;
using System.Diagnostics;

namespace PSW_individual.Service
{
    public class EmailService
    {

        private readonly string companyName = "Tourist company Touria";
        private readonly string email = "mailexample81@gmail.com";
        private readonly string auth = "nmpm qsgm dixv xkqg";
        public readonly GradeRepository _gradeRepository;

        public EmailService(GradeRepository gradeRepository)
        {
            _gradeRepository = gradeRepository;
        }

        private void sendMail(User user, string text, string subject)
        {
            var message = new MimeMessage();
            message.From.Add(new MailboxAddress(companyName, email));
            message.To.Add(new MailboxAddress($"{user.Name} {user.Surname}", user.Email));
            message.Subject = subject;

            message.Body = new TextPart("plain")
            {
                Text = text
            };

            using var client = new MailKit.Net.Smtp.SmtpClient();
            client.Connect("smtp.gmail.com", 587, SecureSocketOptions.StartTls);
            client.Authenticate(email, auth);
            client.Send(message);
            client.Disconnect(true);
        }

        public void SendTourCancellationNotification(Tour canceledTour, List<User> tourists)
        {
            string subject = "Tour you bought is canceled.";

            foreach (var tourist in tourists)
            {
                string text = $@"Dear {tourist.Name},
Unfortunately, the tour '{canceledTour.Name}' has been canceled. In appreciation of your interest, we have credited {canceledTour.Price} points to your account, matching the amount you paid for the tour. You can use these points to receive a discount on your next purchase at any time.
Your current points balance is {tourist.Points}. 
Best regards, {companyName}";

                sendMail(tourist, text, subject);
            }

        }

        public void SendPurchaseConfirmation(User tourist, List<Tour> boughtTours, double priceWithoutDiscount, double pointsUsed)
        {
            string subject = "Thank you for your purchase!";

            string text = $@"Dear {tourist.Name},

Thank you for your purchase! We’re excited to confirm your booking for the following tours:
";
            foreach (var tour in boughtTours)
            {
                text += $"- {tour.Name}: {tour.Price}$\n";
            }

            text += $"\nTotal Price: {priceWithoutDiscount}$";

            if (pointsUsed > 0)
            {
                text += $"\nYou applied {pointsUsed} points as a discount, bringing your final price to {(priceWithoutDiscount - pointsUsed)}$.\n" +
                        $"You now have {tourist.Points} points left.";
            }

            text += "\nWe hope you enjoy your experience!\n\nBest regards,\n" + companyName;

            sendMail(tourist, text, subject);
        }

        public void SendReminderOnTour(Tour tour, IEnumerable<User> tourists)
        {
            string subject = "Reminder: " + tour.Name + " is Just 2 Days Away! ";

            foreach (var tourist in tourists)
            {
                string text = $@"Dear {tourist.Name},
This is a reminder that your tour, '{tour.Name}', is scheduled for '{tour.DateTime.ToLocalTime():yyyy-MM-dd HH:mm}'.
Best regards, {companyName}";

                sendMail(tourist, text, subject);
            }
        }


        public void SendMonthlyReport(User author)
        {
            string subject = "Your monthly report";

            string text = $@"Dear {author.Name},
  This is your monthly report.
  Best regards, {companyName}";

            List<AvgGradeDTO> grades = _gradeRepository.GetMinAndMaxAvgGradeByAuthorId(author.Id);
            text += "Your min and max grades from last month:$\n";

            foreach (var grade in grades)
            {
                text += $"- {grade.TourName}: {grade.AvgValue} ({grade.Count} ratings)$\n";
            }
            if (grades.Count == 0)
            {
                text += "Nothing to show.$\n";
            }



            sendMail(author, text, subject);
        }

    }
}
