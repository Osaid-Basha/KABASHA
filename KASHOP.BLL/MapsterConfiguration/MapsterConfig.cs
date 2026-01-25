using KASHOP.DAL.DTOs.Request;
using KASHOP.DAL.DTOs.Response;
using KASHOP.DAL.Models;
using Mapster;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;

namespace KASHOP.BLL.MapsterConfiguration
{
    public static class MapsterConfig
    {
        public static void MapsterConfRegister()
        {
            TypeAdapterConfig<Category, CategoryResponse>.NewConfig()
                  .Map(dest => dest.UserCreated, src => src.User.UserName);
            TypeAdapterConfig< Category,CategoryUserResponse>.NewConfig()
                  .Map(dest => dest.Name, src => src.CategoryTrnslations.Where(t => t.language == MapContext.Current.Parameters["lang"].ToString()).Select(t=>t.Name).FirstOrDefault());
            TypeAdapterConfig<Product, ProductResponse>.NewConfig()
    .Map(dest => dest.UserCreated, src => src.CreatedBy);

            TypeAdapterConfig<ProductRequest, Product>
    .NewConfig()
    .Ignore(dest => dest.MainImage);

            TypeAdapterConfig<Product, ProductUserResponse>
       .NewConfig()
       .Map(dest => dest.Name, src => src.ProductTrnslations
           .Where(t => t.language == MapContext.Current.Parameters["lang"].ToString())
           .Select(t => t.Name)
           .FirstOrDefault())

       .Map(dest => dest.Description, src => src.ProductTrnslations
           .Where(t => t.language == MapContext.Current.Parameters["lang"].ToString())
           .Select(t => t.Description)
           .FirstOrDefault())

       .Map(dest => dest.MainImage, src =>
           src.MainImage != null
               ? $"http://localhost:5000/images/{Path.GetFileName(src.MainImage)}"
               : null);

            TypeAdapterConfig<Product, ProductResponse>
                .NewConfig()
                .Map(dest => dest.MainImage, src => src.MainImage != null ? $"http://localhost:5000/images/{Path.GetFileName(src.MainImage)}" : null)
                .Map(dest => dest.SubImages, src => src.SubImages != null
                    ? src.SubImages.Select(si => $"http://localhost:5000/images/{Path.GetFileName(si.ImageName)}").ToList()
                    : new List<string>());



            TypeAdapterConfig<Product, ProductDetailsUser>
.NewConfig()
.Map(dest => dest.Name, src => src.ProductTrnslations
   .Where(t => t.language == MapContext.Current.Parameters["lang"].ToString())
   .Select(t => t.Name)
   .FirstOrDefault())

.Map(dest => dest.Description, src => src.ProductTrnslations
   .Where(t => t.language == MapContext.Current.Parameters["lang"].ToString())
   .Select(t => t.Description)
   .FirstOrDefault());










        }
    }
}
