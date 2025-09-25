

using Domain;

namespace Data.Blogs;

public interface IBlogRepositary
{
    Task<Blog> CreateBlog(Blog blog);
    Task<Blog> GetById(int id);
    Task<List<Blog>> GetAllBlog();
    Task DeleteBlog(int id);
}
