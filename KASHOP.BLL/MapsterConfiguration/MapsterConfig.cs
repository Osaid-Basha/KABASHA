using KASHOP.DAL.DTOs.Request;
using KASHOP.DAL.DTOs.Response;
using KASHOP.DAL.Models;
using Mapster;
using System;
using System.Collections.Generic;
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



        }
    }
}
