
using Application.Blogs.Dto;

namespace Application.Blogs;

public interface IBlogApplication
{
    Task<BlogDto> CreateBlog(CreateUpdateBlogDto blog);
    Task<BlogDto> GetById(int id);
    Task<List<BlogDto>> GetAllBlog();
    Task <string> DeleteBlog(int id);
}
