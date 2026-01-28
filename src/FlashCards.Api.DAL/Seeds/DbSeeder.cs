using FlashCards.Api.DAL.Entities;
using FlashCards.Api.DAL.Options;
using FlashCards.Common.Enums;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Options;

namespace FlashCards.Api.DAL.Seeds;

public class DbSeeder(FlashCardsDbContext dbContext, IOptions<DALOptions> options) : IDbSeeder
{
    public void Seed() => SeedAsync().GetAwaiter().GetResult();

    public IList<Guid> CardGuids { get; } = new List<Guid>
    {
        new("beac4442-bac7-4ef3-adea-be5f5c458b07"),
        new("49783723-78fe-4a7a-a42a-1a624d41313a"),
        new("ac92213f-c8b6-4b6e-b91c-932f033c7b57"),
        new("04c2cac7-3b78-48e4-8c3c-a0287477d64f"),
        new("4a551f5a-1662-4703-a122-fc857bbb4cb1"),
        new("c8979236-d6c5-493e-bdf2-05211050ac5d"),
        new("82d3b058-3edd-4e8e-a6f7-7fb141f4160b"),
        new("1f4e5d6a-3c2b-4f9e-dac2-0a1b2c3d4e5f"),
        new("5b6c7d8e-9f0a-4b1c-dac2-1a2b3c4d5e6f"),
        new("0f1e2d3c-4b5a-6c7d-dac2-2b3c4d5e6f7a")
    };

    public IList<Guid> CardCollectionGuids { get; } = new List<Guid>
    {
        new("a04e7df3-dac2-48a7-ad99-654281449d65"),
        new("75459f75-0703-4ef5-dac2-3483454a9bd8"), 
        new("f3e2b1e1-5f4c-4c3a-dac2-08d9c5e5f6a7")
    };

    public IList<Guid> CardResultGuids { get; } = new List<Guid>
    {
        new("c6b98cb5-0825-4b08-b554-780cabbd39a8"),
        new("34f322d2-e145-47d8-b7c9-97d6c54c4831"),
        new("505b8220-af23-4c7e-ac71-d258f0f2a642"),
    };

    public IList<Guid> LectureGuids { get; } = new List<Guid>
    {
        new("d547eec0-db16-413c-aaa0-3a69768b80f1"),
    };

    public IList<Guid> UserGuids { get; } = new List<Guid>
    {
        new("CA6E83A9-50F5-45AC-A941-08DE5E96E601"),
        new("BD2B874C-D0BB-4AFF-A942-08DE5E96E601"),
        new("7A0F45DE-42DF-4AF0-9FC1-BFF9CA0D2235")
    };

    public async Task SeedAsync(CancellationToken cancellationToken = default)
    {
        if (!await dbContext.Database.CanConnectAsync(cancellationToken))
        {
            await dbContext.Database.MigrateAsync(cancellationToken);
        }

        if (options.Value.SeedDemoData)
        {
            // Seed Users
            if (!dbContext.Users.Any())
            {
                dbContext.Users.AddRange(
                    new UserEntity
                    {
                        Id = UserGuids[0],
                        GivenName = "Jack",
                        Surname = "Black",
                        Role = "user",
                        CreatorId = UserGuids[2]
                    },
                    new UserEntity
                    {
                        Id = UserGuids[1],
                        GivenName = "Adam",
                        Surname = "White",
                        Role = "user",
                        CreatorId = UserGuids[2]
                    },
                    new UserEntity
                    {
                        Id = UserGuids[2],
                        GivenName = "Peter",
                        Surname = "Green",
                        Role = "admin",
                        CreatorId = UserGuids[2]
                    }
                        );

                await dbContext.SaveChangesAsync(cancellationToken);
            }

            // Seed CardCollections
            if (!dbContext.CardCollection.Any())
            {
                dbContext.CardCollection.AddRange(
                    new CardCollectionEntity
                    {
                        Id = CardCollectionGuids[0],
                        Title = "Math Basics",
                        CardsStartTime = DateTime.UtcNow.AddDays(-30),
                        CardsEndTime = DateTime.UtcNow.AddDays(7),
                        Description = "Simple arithmetic and number sense",
                        CreatorId = UserGuids[0]
                    },
                    new CardCollectionEntity
                    {
                        Id = CardCollectionGuids[1],
                        Title = "Science Facts",
                        CardsStartTime = DateTime.UtcNow.AddDays(1),
                        CardsEndTime = DateTime.UtcNow.AddDays(4),
                        Description = "Basic science trivia",
                        CreatorId = UserGuids[0]
                    },
                    new CardCollectionEntity
                    {
                        Id = CardCollectionGuids[2],
                        Title = "History 101",
                        CardsStartTime = DateTime.UtcNow.AddDays(10),
                        CardsEndTime = DateTime.UtcNow.AddDays(20),
                        Description = "Fundamental historical events",
                        CreatorId = UserGuids[1]
                    });

                await dbContext.SaveChangesAsync(cancellationToken);
            }

            // Seed Cards
            if (!dbContext.Cards.Any())
            {
                dbContext.Cards.AddRange(
                    new CardEntity
                    {
                        Id = CardGuids[0],
                        QuestionType = CardQuestionType.Text,
                        QuestionText = "What is 7 + 5?",
                        AnswerType = CardAnswerType.Text,
                        CorrectAnswerText = "12",
                        Description = "Basic Addition",
                        CardCollectionId = CardCollectionGuids[0],
                        CreatorId = UserGuids[0]
                    },
                    new CardEntity
                    {
                        Id = CardGuids[1],
                        QuestionType = CardQuestionType.Text,
                        QuestionText = "What is the square root of 81?",
                        AnswerType = CardAnswerType.Text,
                        CorrectAnswerText = "9",
                        Description = "Square root problem",
                        CardCollectionId = CardCollectionGuids[0],
                        CreatorId = UserGuids[0]
                    },
                    new CardEntity
                    {
                        Id = CardGuids[2],
                        QuestionType = CardQuestionType.Text,
                        QuestionText = "Solve for x: 2x + 3 = 11",
                        AnswerType = CardAnswerType.Text,
                        CorrectAnswerText = "4",
                        Description = "Simple algebra",
                        CardCollectionId = CardCollectionGuids[0],
                        CreatorId = UserGuids[0]
                    },
                    new CardEntity
                    {
                        Id = CardGuids[3],
                        QuestionType = CardQuestionType.Text,
                        QuestionText = "What is the derivate of x^2?",
                        AnswerType = CardAnswerType.Text,
                        CorrectAnswerText = "2x",
                        Description = "Basic calculus",
                        CardCollectionId = CardCollectionGuids[0],
                        CreatorId = UserGuids[0]
                    },
                    new CardEntity
                    {
                        Id = CardGuids[4],
                        QuestionType = CardQuestionType.Text,
                        QuestionText = "What gas do plants absorb from the atmosphere?",
                        AnswerType = CardAnswerType.Text,
                        CorrectAnswerText = "Carbon dioxide",
                        Description = "Photosynthesis basics",
                        CardCollectionId = CardCollectionGuids[1],
                        CreatorId = UserGuids[0]
                    },
                    new CardEntity
                    {
                        Id = CardGuids[5],
                        QuestionType = CardQuestionType.Image,
                        QuestionImageUrl = "https://via.placeholder.com/300?text=H2O",
                        QuestionText = "What is the chemical symbol for water?",
                        AnswerType = CardAnswerType.None,
                        CorrectAnswerText = "H2O",
                        Description = "Periodic table",
                        CardCollectionId = CardCollectionGuids[1],
                        CreatorId = UserGuids[0]
                    },
                    new CardEntity
                    {
                        Id = CardGuids[6],
                        QuestionType = CardQuestionType.Text,
                        QuestionText = "What planet is known as the Red Planet?",
                        AnswerType = CardAnswerType.Text,
                        CorrectAnswerText = "Mars",
                        Description = "Astronomy trivia",
                        CardCollectionId = CardCollectionGuids[1],
                        CreatorId = UserGuids[0]
                    },
                    new CardEntity
                    {
                        Id = CardGuids[7],
                        QuestionType = CardQuestionType.Text,
                        QuestionText = "Who was the first President of the United States?",
                        AnswerType = CardAnswerType.Text,
                        CorrectAnswerText = "George Washington",
                        Description = "American history",
                        CardCollectionId = CardCollectionGuids[2],
                        CreatorId = UserGuids[1]
                    },
                    new CardEntity
                    {
                        Id = CardGuids[8],
                        QuestionType = CardQuestionType.Text,
                        QuestionText = "In which year did World War II end?",
                        AnswerType = CardAnswerType.Text,
                        CorrectAnswerText = "1945",
                        Description = "20th century history",
                        CardCollectionId = CardCollectionGuids[2],
                        CreatorId = UserGuids[1]
                    },
                    new CardEntity
                    {
                        Id = CardGuids[9],
                        QuestionType = CardQuestionType.Text,
                        QuestionText = "What ancient civilization built the pyramids?",
                        AnswerType = CardAnswerType.Text,
                        CorrectAnswerText = "The Egyptians",
                        Description = "Ancient history",
                        CardCollectionId = CardCollectionGuids[2],
                        CreatorId = UserGuids[1]
                    }
                    );


                await dbContext.SaveChangesAsync(cancellationToken);
            }

            // Seed Lectures
            if (!dbContext.Lectures.Any())
            {
                dbContext.Lectures.AddRange(
                    new LectureEntity
                    {
                        Id = LectureGuids[0],
                        IsCompleted = true,
                        CardCollectionId = CardCollectionGuids[0],
                        CreatorId = UserGuids[1],
                        StartedAt = DateTimeOffset.UtcNow,
                    });

                await dbContext.SaveChangesAsync(cancellationToken);
            }

            // Seed CardResults (last, after all dependencies exist)
            if (!dbContext.CardResults.Any())
            {
                dbContext.CardResults.AddRange(
                    new CardResultEntity
                    {
                        Id = CardResultGuids[0],
                        CardId = CardGuids[0],
                        LectureId = LectureGuids[0],
                        AnsweredAt = DateTime.UtcNow.AddMinutes(60),
                        CreatorId = UserGuids[1]
                    },
                    new CardResultEntity
                    {
                        Id = CardResultGuids[1],
                        CardId = CardGuids[1],
                        LectureId = LectureGuids[0],
                        AnsweredAt = DateTime.UtcNow.AddMinutes(63),
                        CreatorId = UserGuids[1]
                    },
                    new CardResultEntity
                    {
                        Id = CardResultGuids[2],
                        CardId = CardGuids[2],
                        LectureId = LectureGuids[0],
                        AnsweredAt = DateTime.UtcNow.AddMinutes(65),
                        CreatorId = UserGuids[1]
                    });

                await dbContext.SaveChangesAsync(cancellationToken);
            }
        }
    }
}
