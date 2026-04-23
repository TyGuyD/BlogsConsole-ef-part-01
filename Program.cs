using NLog;
using System;
using System.Linq;
using System.Collections.Generic;

string path = Directory.GetCurrentDirectory() + "//nlog.config";

// create instance of Logger
var logger = LogManager.Setup().LoadConfigurationFromFile(path).GetCurrentClassLogger();

logger.Info("Program started");

var db = new DataContext();


while (true)
{
    Console.WriteLine("\nSelect an option:");
    Console.WriteLine("1. Display all blogs");
    Console.WriteLine("2. Add Blog");
    Console.WriteLine("3. Create Post");
    Console.WriteLine("4. Display Posts");
    Console.WriteLine("5. Exit");

    var choice = Console.ReadLine();

    switch (choice)
    {
        case "1":
            DisplayAllBlogs(db);
            break;
        case "2":
            AddBlog(db, logger);
            break;
        case "3":
            CreatePost(db, logger);
            break;
        case "4":
            DisplayPosts(db);
            break;
        case "5":
            logger.Info("Program ended");
            return;
        default:
            Console.WriteLine("Invalid option. Please try again.");
            break;
    }
}

void DisplayAllBlogs(DataContext db)
{
    var blogs = db.Blogs.OrderBy(b => b.Name).ToList();
    Console.WriteLine("All blogs in the database:");
    foreach (var blog in blogs)
    {
        Console.WriteLine($"- {blog.Name}");
    }
}

void AddBlog(DataContext db, Logger logger)
{
    Console.Write("Enter a name for a new Blog: ");
    var name = Console.ReadLine();

    if (string.IsNullOrWhiteSpace(name))
    {
        Console.WriteLine("Blog name cannot be empty.");
        return;
    }

    var blog = new Blog { Name = name };
    db.AddBlog(blog);
    logger.Info("Blog added - {name}", name);
}

void CreatePost(DataContext db, Logger logger)
{
    var blogs = db.Blogs.OrderBy(b => b.Name).ToList();
    if (!blogs.Any())
    {
        Console.WriteLine("No blogs available. Please add a blog first.");
        return;
    }

    Console.WriteLine("Select a blog to post to:");
    for (int i = 0; i < blogs.Count; i++)
    {
        Console.WriteLine($"{i + 1}. {blogs[i].Name}");
    }

    if (!int.TryParse(Console.ReadLine(), out int blogChoice) || blogChoice < 1 || blogChoice > blogs.Count)
    {
        Console.WriteLine("Invalid selection.");
        return;
    }

    var selectedBlog = blogs[blogChoice - 1];

    Console.Write("Enter the Post title: ");
    var title = Console.ReadLine();
    Console.Write("Enter the Post content: ");
    var content = Console.ReadLine();

    if (string.IsNullOrWhiteSpace(title) || string.IsNullOrWhiteSpace(content))
    {
        Console.WriteLine("Post title and content cannot be empty.");
        return;
    }

    var post = new Post { Title = title, Content = content, BlogId = selectedBlog.BlogId };
    db.Posts.Add(post);
    db.SaveChanges();
    logger.Info("Post added to blog - {blogName}", selectedBlog.Name);
}

void DisplayPosts(DataContext db)
{
    var blogs = db.Blogs.OrderBy(b => b.Name).ToList();
    if (!blogs.Any())
    {
        Console.WriteLine("No blogs available.");
        return;
    }

    Console.WriteLine("Select a blog to view posts:");
    for (int i = 0; i < blogs.Count; i++)
    {
        Console.WriteLine($"{i + 1}. {blogs[i].Name}");
    }

    if (!int.TryParse(Console.ReadLine(), out int blogChoice) || blogChoice < 1 || blogChoice > blogs.Count)
    {
        Console.WriteLine("Invalid selection.");
        return;
    }

    var selectedBlog = blogs[blogChoice - 1];
    var posts = db.Posts.Where(p => p.BlogId == selectedBlog.BlogId).ToList();

    Console.WriteLine($"Blog: {selectedBlog.Name}");
    Console.WriteLine($"Number of Posts: {posts.Count}");

    foreach (var post in posts)
    {
        Console.WriteLine($"- Title: {post.Title}\n  Content: {post.Content}");
    }
}