using FlashCards.Common.Objects.Models.Lecture;

namespace FlashCards.Api.BL.Facades.Interfaces;

public interface ILectureFacade
{
    Task<LectureDetailModel> StartLecture(Guid cardCollectionId, Guid userId);
    Task<LectureDetailModel> EndLecture(Guid lectureId);
}