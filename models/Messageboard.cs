class Comment
{
    public Guid Id { get; }
    public string Description { get; set; }
    public DateTime CreatedAt { get; set; }
    public string CommentName { get; set; }

    public Comment(string Description, string CommentName, DateTime)
    {
        CreatedAt = DateTime.Now;
        Id = Guid.NewGuid();


        if (Description.Length < 1 && Description.Length > 300)
        {
            throw new ArgumentException();
        }
        if (CommentName.Length < 1 && CommentName.Length > 100)
        {
            throw new ArgumentException();
        }
    }
}