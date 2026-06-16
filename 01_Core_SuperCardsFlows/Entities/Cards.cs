namespace _01_Core_SuperCardsFlows.Entities
{
    /// <summary>
    /// Shared fields for all domain entities.
    /// </summary>
    public abstract class BaseEntity
    {
        public int Id { get; set; }
        public required string Name { get; set; }
        public DateTime CreatedDate { get; set; }
        public DateTime? ModifiedDate { get; set; } = null;
        public string? CreatedBy { get; set; } = string.Empty;
        public string? ModifiedBy { get; set; } = string.Empty;
        public string? Description { get; set; } = string.Empty;
    }

    /// <summary>
    /// A folder or deck that groups cards and child collections.
    /// </summary>
    public class CardCollection : BaseEntity
    {
        public int? CategoryId { get; set; }
        public Category? Category { get; set; }
        public List<Cards> Cards { get; set; } = [];
        public List<CardCollection> Collections { get; set; } = [];
        public string CoverPic { get; set; } = string.Empty;
        public string Icon { get; set; } = string.Empty;
        public int? ParentCollectionId { get; set; }
        public CardCollection? Parent { get; set; }
        public int Order { get; set; }
    }

    /// <summary>
    /// A high-level card grouping, such as Study, ToDo, or Game.
    /// </summary>
    public class Category : BaseEntity
    {
        public string Icon { get; set; } = string.Empty;
        public int Order { get; set; }
    }

    /// <summary>
    /// A study, task, or game card that can contain one or more questions.
    /// </summary>
    public class Cards : BaseEntity
    {
        public int? CardCollectionId { get; set; }
        public CardCollection? CardCollection { get; set; }
        public string CoverPic { get; set; } = string.Empty;
        public List<Question> Questions { get; set; } = [];
        public int Order { get; set; }
    }

    /// <summary>
    /// Supported question formats for review and game cards.
    /// </summary>
    public enum QuestionType
    {
        MultipleChoice = 1,
        TrueFalse = 2,
        ShortAnswer = 3
    }

    /// <summary>
    /// A question attached to a card, with answers for quizzes or review.
    /// </summary>
    public class Question : BaseEntity
    {
        public int CardId { get; set; }
        public Cards? Card { get; set; }
        public required string Text { get; set; }
        public QuestionType Type { get; set; }
        public List<Answer> Answers { get; set; } = [];
        public string? Explanation { get; set; } = string.Empty;
        public int Order { get; set; }
    }

    /// <summary>
    /// A possible answer for a question.
    /// </summary>
    public class Answer : BaseEntity
    {
        public int QuestionId { get; set; }
        public Question? Question { get; set; }
        public required string Text { get; set; }
        public bool IsCorrect { get; set; }
        public int Order { get; set; }
    }
}
