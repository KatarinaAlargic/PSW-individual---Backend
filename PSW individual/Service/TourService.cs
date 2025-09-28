using Hangfire;
using Microsoft.AspNetCore.Http;
using PSW_individual.DTO;
using PSW_individual.Model;
using PSW_individual.Model.Enums;
using PSW_individual.Repository;
using PSW_individual.Service.Interface;
using System.Linq.Expressions;

namespace PSW_individual.Service
{
    public class TourService : ITourService
    {
        public readonly TourRepository _tourRepository;
        public readonly IPurchaseService _purchaseService;
        public readonly EmailService _emailService;

        public TourService(TourRepository tourRepository, IPurchaseService purchaseService, EmailService emailService)
        {
            _tourRepository = tourRepository;
            _purchaseService = purchaseService;
            _emailService = emailService;
        }

        public Tour Get(long id)
        {
            return _tourRepository.Get(id);
        }

        public Tour Add(TourDTO tourDTO, User loggedUser)
        {
            Tour tour = new Tour
            {
                Name = tourDTO.Name,
                Description = tourDTO.Description,
                Price = tourDTO.Price,
                Status = TourStatus.Draft,
                Difficulty = Enum.TryParse(tourDTO.Difficulty, out TourDifficulty difficulty) ? difficulty : throw new Exception("Exception during creating new tour: unsupported enumeration: TourDifficulty, value: " + tourDTO.Difficulty),
                DateTime = DateTime.TryParse(tourDTO.DateTime, out DateTime dateTime)
                            ? dateTime.ToUniversalTime()  // Converts local time to UTC
                            : throw new Exception("Exception during creating new tour: unsupported DateTime format: " + tourDTO.DateTime),
                CategoryId = tourDTO.CategoryId,
                AuthorId = loggedUser.Id,
            };
            Tour createdTour = _tourRepository.Add(tour);

            BackgroundJob.Schedule<IJobService>(x => x.RemindTouristsAboutTour(tour.Id), tour.DateTime.AddDays(-2));
            return createdTour;
        }

        public void AddKeyPoint(long tourId, KeyPointDTO keyPointDTO)
        {
            Tour tour = Get(tourId);
            savePictureFile(keyPointDTO);
            tour.AddKeyPoint(keyPointDTO);
            _tourRepository.Update(tour);
        }

        public List<Tour> GetByAuthorAndStatus(User loggedAuthor, string statusString)
        {
            bool success = Enum.TryParse(statusString, out TourStatus status);
            if (!success) throw new Exception("Exception during getting tours by statys: unsupported enumeration: TourStatus");
            return _tourRepository.GetByAuthorIdAndStatus(loggedAuthor.Id, status);
        }

        public void Publish(User user, long tourId) //TODO: preporuci turu
        {
            Tour tour = Get(tourId);
            if (tour.AuthorId != user.Id)
            {
                throw new Exception("You can publish only your tours.");
            }
            tour.Publish();
            _emailService.RecommendTour(tour);
            _tourRepository.Update(tour);

        }

        public void Cancel(User user, long tourId)
        {
            Tour tour = Get(tourId);
            if (tour.AuthorId != user.Id)
            {
                throw new Exception("You can cancel only your tours.");
            }
            tour.Cancel();
            _purchaseService.NotifyBuyersAboutTourCancellation(tour);

            _tourRepository.Update(tour);

        }

        private async Task savePictureFile(KeyPointDTO keyPointDTO)
        {
            if (keyPointDTO.PictureFile != null && keyPointDTO.PictureFile.Length > 0)
            {
                var filePath = Path.Combine("static/pictures", keyPointDTO.PictureFile.FileName);

                using (var stream = new FileStream(filePath, FileMode.Create))
                {
                    await keyPointDTO.PictureFile.CopyToAsync(stream);

                }
            }
        }

        public List<Tour> GetAllPublished()
        {
            return _tourRepository.GetAllPublished();
        }

        public bool DidHappenInLastMonth(long tourId)
        {
            Tour tour = Get(tourId);
            DateTime oneMonthAgo = DateTime.Now.AddMonths(-1);
            return tour.DateTime > oneMonthAgo && tour.DateTime <= DateTime.Now;
        }

        public List<Tour> GetByRewardedAuthor()
        {
            return _tourRepository.GetByRewardedAuthor();
        }
    }
}
