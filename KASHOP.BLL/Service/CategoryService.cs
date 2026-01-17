using Azure.Core;
using KASHOP.DAL.DTOs.Request;
using KASHOP.DAL.DTOs.Response;
using KASHOP.DAL.Models;
using KASHOP.DAL.repository;
using Mapster;
using System;
using System.Collections.Generic;
using System.Text;

namespace KASHOP.BLL.Service
{
    public class CategoryService : ICategoryService
    {
        private readonly ICategoryRepository _repository;

        public CategoryService(ICategoryRepository repository)
        {
            _repository = repository;
        }
        public CategoryResponse Create(CategoryRequest Request)
        {
            var category = Request.Adapt<Category>();
            _repository.Create(category);
            return category.Adapt<CategoryResponse>();

        }

        public List<CategoryResponse> GetAll()
        {
            var Categories = _repository.GetAll();
            var response = Categories.Adapt<List<CategoryResponse>>();
            return response;
        }
    }
}
