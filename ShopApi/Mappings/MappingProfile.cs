using System;
using AutoMapper;
using ShopApi.Models;
using ShopApi.DTOs;

namespace ShopApi.Mappings;

public class MappingProfile : Profile
{
    public MappingProfile()
    {
        // Customer
        CreateMap<CreateCustomerDto, Customer>()
            .ForMember(dest => dest.Id, opt => opt.Ignore())
            .ForMember(dest => dest.CreatedAt, opt => opt.MapFrom(_ => DateTime.UtcNow));

        CreateMap<UpdateCustomerDto, Customer>()
            .ForMember(dest => dest.CreatedAt, opt => opt.Ignore());

        CreateMap<Customer, CustomerResponseDto>();

        // OrderItem
        CreateMap<CreateOrderItemDto, OrderItem>()
            .ForMember(dest => dest.Id, opt => opt.Ignore());

        CreateMap<UpdateOrderItemDto, OrderItem>();

        CreateMap<OrderItem, OrderItemResponseDto>();

        // Order
        CreateMap<CreateOrderDto, Order>()
            .ForMember(dest => dest.Id, opt => opt.Ignore())
            .ForMember(dest => dest.PlacedAt, opt => opt.MapFrom(_ => DateTime.UtcNow));

        CreateMap<UpdateOrderDto, Order>()
            .ForMember(dest => dest.PlacedAt, opt => opt.Ignore());

        CreateMap<Order, OrderResponseDto>();

        // Product
        CreateMap<CreateProductDto, Product>()
            .ForMember(dest => dest.Id, opt => opt.Ignore());

        CreateMap<UpdateProductDto, Product>();

        CreateMap<Product, ProductResponseDto>()
            .ForMember(dest => dest.CategoryName, opt => opt.MapFrom(src => src.Category != null ? src.Category.Name : null));

        // Category
        CreateMap<CreateCategoryDto, Category>()
            .ForMember(dest => dest.Id, opt => opt.Ignore());

        CreateMap<UpdateCategoryDto, Category>();

        CreateMap<Category, CategoryResponseDto>();
    }
}
