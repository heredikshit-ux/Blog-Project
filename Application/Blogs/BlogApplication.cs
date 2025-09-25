

using Application.Blogs.Dto;
using Data.Blogs;
using Domain;

namespace Application.Blogs;

public class BlogApplication:IBlogApplication
{
    private readonly IBlogRepositary _blogRepositary;

    public BlogApplication(IBlogRepositary blogRepositary)
    {
        _blogRepositary = blogRepositary;
    }

    public async Task<BlogDto> CreateBlog(CreateUpdateBlogDto input)
    {
        var blog = new Blog();
        blog.Tiltle = input.Title;
        blog.Description = input.Description;
        blog.UpdatedDate =  DateTime.Now;
        blog.CreatedDate = DateTime.Now;
        blog.EmployeeId = input.EmployeeId;
        var result = await _blogRepositary.CreateBlog(blog);
        var blogDto = new BlogDto();
        blogDto.Id = result.Id;

        return blogDto;
    }

    public async Task<string> DeleteBlog(int id)
    {
        await _blogRepositary.DeleteBlog(id);
        return "Deleted";
    }

    public async Task<List<BlogDto>> GetAllBlog()
    {
        var data = await _blogRepositary.GetAllBlog();
        var blogs = data.Select(x => new BlogDto()
        {
            Id = x.Id,
            Tiltle = x.Tiltle,
            Description = x.Description,
            UpdatedDate = x.UpdatedDate,
            CreatedDate = x.CreatedDate,
        }).ToList();

        return blogs;
    }

    public async Task<BlogDto> GetById(int id)
    {
        var result = await _blogRepositary.GetById(id);
        var data = new BlogDto()
        {
            Id= result.Id,
            Tiltle = result.Tiltle,
            Description = result.Description,
            CreatedDate = result.CreatedDate,
            UpdatedDate = result.UpdatedDate,
        };

        return data;    
    }
}
