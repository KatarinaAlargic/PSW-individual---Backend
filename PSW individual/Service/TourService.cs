using Microsoft.AspNetCore.Http;
using PSW_individual.DTO;
using PSW_individual.Model;
using PSW_individual.Model.Enums;
using PSW_individual.Repository;
using PSW_individual.Service.Interface;
using System.Net.NetworkInformation;

namespace PSW_individual.Service
{
    public class TourService : ITourService
    {
        public readonly TourRepository _tourRepository;

        public TourService(TourRepository tourRepository)
        {
            _tourRepository = tourRepository;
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
                Date = DateOnly.TryParse(tourDTO.Date, out DateOnly date) ? date : throw new Exception("Exception during creating new tour: unsupported date format: " + tourDTO.Date),
                CategoryId = tourDTO.CategoryId,
                AuthorId = loggedUser.Id,
            };
            return _tourRepository.Add(tour);
        }
        public void AddKeyPoint(long tourId, KeyPointDTO keyPointDTO)
        {
            Tour tour = Get(tourId);
            SavePictureFile(keyPointDTO);
            tour.AddKeyPoint(keyPointDTO);
            _tourRepository.Update(tour);
        }


        private async Task SavePictureFile(KeyPointDTO keyPointDTO)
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

        public Tour Get(long id)
        {
            return _tourRepository.Get(id);
        }

      

        public List<Tour> GetByAuthorAndStatus(User loggedAuthor, string statusString)
        {
            bool success = Enum.TryParse(statusString, out TourStatus status);
            if (!success) throw new Exception("Exception during getting tours by statys: unsupported enumeration: TourStatus");
            return _tourRepository.GetByAuthorIdAndStatus(loggedAuthor.Id, status);
        }

       
    }
}
