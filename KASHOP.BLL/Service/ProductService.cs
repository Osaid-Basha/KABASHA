using KASHOP.DAL.DTOs.Request;
using KASHOP.DAL.DTOs.Response;
using KASHOP.DAL.Models;
using KASHOP.DAL.repository;
using Mapster;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Text;

namespace KASHOP.BLL.Service
{
    public class ProductService : IProductService
    {
        private readonly IProductRepository _productRepository;
        private readonly IFileService _fileService;

        public ProductService(IProductRepository productRepository,IFileService fileService)
        {
            _productRepository = productRepository;
            _fileService = fileService;
        }
        
        public async Task<ProductResponse> CreateProductAsync(ProductRequest Request)
        {
            var product = Request.Adapt<Product>();
            if (Request.MainImage != null)
            {
                var imagePath = await _fileService.UploadAsync(Request.MainImage);
                product.MainImage = imagePath;
            }
            if (Request.SubImages != null)
            {
                product.SubImages = new List<ProductImage>();
                foreach (var image in Request.SubImages)
                {
                    var imagePath = await _fileService.UploadAsync(image);
                    product.SubImages.Add(new ProductImage { ImageName = imagePath });
                }
            }


            var result = await _productRepository.AddAsync(product);
            return result.Adapt<ProductResponse>();
        }
        public async Task<List<ProductResponse>> GetAllProductsAdminAsync(string lang)
        {
            var Products = await _productRepository.GetAllAsync();
            foreach (var Produc in Products)
            {
                Produc.ProductTrnslations = Produc.ProductTrnslations.Where(t => t.language == lang)
                    .ToList();


            }

            var response = Products.Adapt<List<ProductResponse>>();
            return response;
        }

        public async Task<List<ProductUserResponse>> GetAllProductsUserAsync(string lang = "en", int page=1,int limit=3,string ? search=null, string? description=null)
        {
            var query = _productRepository.Query();
            if(search is not null)
            {
                query=query.Where(p=>p.ProductTrnslations.Any(t => t.language == lang && t.Name.Contains(search) || t.Description.Contains(description) ));
            }
            var totalCount = await query.CountAsync();

            query = query.Skip((page - 1) * limit).Take(limit);
            var response = query.BuildAdapter().AddParameters("lang", lang)
                .AdaptToType<List<ProductUserResponse>>();
            return response;
            

        }

        public async Task<ProductDetailsUser> GetUserDetails(string lang, int id)
        {
            var product = await  _productRepository.GetByIdAsync(id);
            var response = product.BuildAdapter().AddParameters("lang", lang)
                .AdaptToType<ProductDetailsUser>();
            return response;
        }
    }
}
