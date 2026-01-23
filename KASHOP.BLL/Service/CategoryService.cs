using Azure.Core;
using KASHOP.DAL.DTOs.Request;
using KASHOP.DAL.DTOs.Response;
using KASHOP.DAL.Models;
using KASHOP.DAL.repository;
using Mapster;
using Microsoft.AspNetCore.Http.HttpResults;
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
        public async Task<CategoryResponse> CreateCategoryAsync(CategoryRequest Request)
        {

            var category = Request.Adapt<Category>();


            await _repository.CreateAsync(category);
            return category.Adapt<CategoryResponse>();

        }

        public async Task<List<CategoryResponse>> GetAllCategoryAdminAsync(string lang)
        {
            var Categories = await _repository.GetAllAsync();
            foreach (var Category in Categories) 
            {
                Category.CategoryTrnslations=Category.CategoryTrnslations.Where(t => t.language == lang)
                    .ToList();


            }

            var response = Categories.Adapt<List<CategoryResponse>>(  );
            return response;
        }
        public async Task<List<CategoryUserResponse>> GetAllCategoryUserAsync(string lang)
        {
            var Categories = await _repository.GetAllAsync();
            var response = Categories.BuildAdapter().AddParameters("lang", lang)
                .AdaptToType<List<CategoryUserResponse>>();
            return response;
        }
        public async Task<BaseResponse> DeleteCategoryAsync(int id)
        {
            try
            {
                var catgory = await _repository.GetByIdAsync(id);
                if (catgory == null)
                {
                    return new BaseResponse
                    {
                        Massege = "Category Not Found",
                        Success = false,
                        Errors = new List<string> { "Category with the provided ID does not exist." }
                    };
                }
                _repository.Delete(catgory);
                return new BaseResponse
                {
                    Massege = "Category Deleted Successfully",
                    Success = true,
                    Errors = null
                };
            }
            catch (Exception ex)
            {
                return new BaseResponse
                {
                    Massege = "An error occurred while deleting the category.",
                    Success = false,
                    Errors = new List<string> { ex.Message }
                };

            }
        }

        public async Task<BaseResponse> UpdateCateoryAsync(int id, CategoryRequest request)
        {
            try
            {
                var existingCategory = await _repository.GetByIdAsync(id);
                if (existingCategory == null)
                {
                    return new BaseResponse
                    {
                        Massege = "Category Not Found",
                        Success = false,
                        Errors = new List<string> { "Category with the provided ID does not exist." }
                    };
                }
                if (request.CategoryTrnslations != null)
                {
                    foreach (var trnsl in request.CategoryTrnslations)
                    {
                        var existingTrnsl = existingCategory.CategoryTrnslations
                            .FirstOrDefault(t => t.language == trnsl.language);
                        if (existingTrnsl != null)
                        {
                            existingTrnsl.Name = trnsl.Name;

                        }
                        else
                        {
                            existingCategory.CategoryTrnslations.Add(new CategoryTrnslation
                            {
                                Name = trnsl.Name,
                                language = trnsl.language,
                            });
                        }
                    }


                }
                await _repository.UpdateAsync(existingCategory);
                return new BaseResponse
                {
                    Massege = "Category Updated Successfully",
                    Success = true,
                    Errors = null
                };
            }
            catch (Exception ex)
            {
                return new BaseResponse
                {
                    Massege = "An error occurred while updating the category.",
                    Success = false,
                    Errors = new List<string> { ex.Message }
                };
            }
        }

        public async Task<BaseResponse> ToggleStatusAsync(int id)
        {
            try
            {
                var category = await _repository.GetByIdAsync(id);
                if (category == null)
                {
                    return new BaseResponse
                    {
                        Massege = "Category Not Found",
                        Success = false,
                        Errors = new List<string> { "Category with the provided ID does not exist." }
                    };
                }
                category.status = category.status == Status.Active? Status.Active : Status.InActive;
                
                await _repository.UpdateAsync(category);
                return new BaseResponse
                {
                    Massege = "Category status toggled successfully",
                    Success = true,
                    Errors = null
                };
            }
            catch (Exception ex)
            {
                return new BaseResponse
                {
                    Massege = "An error occurred while toggling the category status.",
                    Success = false,
                    Errors = new List<string> { ex.Message }
                };
            }
        }
    }
}
