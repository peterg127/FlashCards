using FlashCards.Common.Objects.Models.Lecture;

namespace FlashCards.Web.BL.Facades
{
    public class LectureFacade(ILectureApiClient apiClient)
    {
        public async Task<LectureDetailModel> StartLectureAsync(Guid cardCollectionId)
        {
            return await apiClient.StartAsync(cardCollectionId);
        }

        public async Task<LectureDetailModel> EndLectureAsync(Guid lectureId)
        {
            return await apiClient.EndAsync(lectureId);
        }

        public async Task<LectureDetailModel> GetLectureByIdAsync(Guid lectureId)
        {
            return await apiClient.LecturesGetAsync(lectureId);
        }

        public async Task<bool> DeleteLectureAsync(Guid lectureId)
        {
            await apiClient.LecturesDeleteAsync(lectureId);
            return true;
        }
    }
}