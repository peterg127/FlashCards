using FlashCards.Api.DAL.Entities.Interfaces;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace FlashCards.Api.DAL.Entities;

public record CardCollectionEntity : IEntity
{
    public Guid Id { get; set; }
    public required string Title { get; set; }
    public  string? Description { get; set; }
    public ICollection<CardEntity> Cards { get; init; } = [];
    public ICollection<CardCollectionForUserEntity> Users { get; init; } = [];


}
