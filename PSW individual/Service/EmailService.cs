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
        public readonly PurchaseRepository _purchaseRepository;
        public readonly IUserService _userService;

        public EmailService(GradeRepository gradeRepository, PurchaseRepository purchaseRepository, IUserService userService)
        {
            _gradeRepository = gradeRepository;
            _purchaseRepository = purchaseRepository;
            _userService = userService;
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

            string text = $"Dear {author.Name}, \nHere is your monthly report for your tours last month:\n";

            List<PurchaseReportDTO> purchases = _purchaseRepository.GetAuthorPurchasesForLastMonth(author.Id);
            List<AvgGradeDTO> avgGrades = _gradeRepository.GetMinAndMaxAvgGradeByAuthorId(author.Id);

            text += "\n\nTour Sales:\n";

            if (purchases.Count == 0)
            {
                text += "Nothing to show.\n";
            }

            foreach (var purchase in purchases)
            {
                text += $"- {purchase.TourName}: {purchase.Count} purchases\n";
            }


            text += "\n\nBest-rated and lowest-rated tours:\n";


            foreach (var avgGrade in avgGrades)
            {
                text += $"- {avgGrade.TourName}: {avgGrade.AvgValue} ({avgGrade.Count} ratings)\n";
            }
            if (avgGrades.Count == 0)
            {
                text += "Nothing to show.\n";
            }

            text += "\n\nBest regards,\n" + companyName;

            sendMail(author, text, subject);
        }

        public void RecommendTour(Tour createdTour)
        {
            List<User> users = _userService.GetInterestedUsers(createdTour.CategoryId).ToList();
            foreach (var user in users)
            {
                sendRecommendation(user, createdTour);
            }
        }

        private void sendRecommendation(User user, Tour createdTour)
        {
            string subject = "New tour recommendation";

            string text = $"Dear {user.Name},\n\nWe have a new tour recommendation for you:\n";

            text += "\nTour Info:\n";
            text += $"Name: {createdTour.Name}\n";
            text += $"Description: {createdTour.Description}\n";
            text += $"Difficulty: {createdTour.Difficulty}\n";
            text += $"Price: ${createdTour.Price}\n";
            text += $"Date & Time: {createdTour.DateTime:dd.MM.yyyy HH:mm}\n"; 

            text += "\nBest regards,\n" + companyName;

            sendMail(user, text, subject);
        }

        public void SendBlockNotification(User user)
        {
            string subject = "Account Blocked Notification";

            string text = $"Dear {user.Name},\n\n";
            text += "We want to inform you that your account has been temporarily blocked due to repeated violations of our system rules.\n";
            text += "While your account is blocked, you will not be able to log in or use our services.\n\n";
            text += "If you believe this action was taken in error, please contact our support team for further assistance.\n\n";
            text += "Best regards,\n";
            text += companyName;

            sendMail(user, text, subject);
        }
        public void SendUnblockNotification(User user)
        {
            string subject = "Account Unblocked Notification";

            string text = $"Dear {user.Name},\n\n";
            text += "We are happy to inform you that your account is unblocked.\n";
            text += "You are able to log in and use our services.\n\n";
            text += "Best regards,\n";
            text += companyName;

            sendMail(user, text, subject);
        }

        public void ProblemReportedNotification(User user, Tour tour)
        {
            string subject = "Account Unblocked Notification";

            string text = $"Dear {user.Name},\n\n";
            text += $"You have new problem reported on tour {tour.Name}.\n";
            text += "Best regards,\n";
            text += companyName;

            sendMail(user, text, subject);
        }
    }
}

