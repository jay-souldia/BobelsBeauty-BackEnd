using AutoMapper;
using BobelsBeauty.Application.DTOs.Appointment;
using BobelsBeauty.Application.DTOs.ContactRequest;
using BobelsBeauty.Application.DTOs.Customer;
using BobelsBeauty.Application.DTOs.Employee;
using BobelsBeauty.Application.DTOs.GiftCard;
using BobelsBeauty.Application.DTOs.Order;
using BobelsBeauty.Application.DTOs.Product;
using BobelsBeauty.Application.DTOs.Review;
using BobelsBeauty.Application.DTOs.Service;
using BobelsBeauty.Application.DTOs.ServiceCategory;
using BobelsBeauty.Application.DTOs.Training;
using BobelsBeauty.Application.DTOs.TrainingRequest;
using BobelsBeauty.Domain.Entities;

namespace BobelsBeauty.Application.Mappings;

public class MappingProfile : Profile
{
    public MappingProfile()
    {
        // DTO -> Entity (Create/Update)
        CreateMap<CreateServiceDto, Service>();
        CreateMap<UpdateServiceDto, Service>();
        CreateMap<CreateTrainingDto, Training>();
        CreateMap<UpdateTrainingDto, Training>();
        CreateMap<CreateProductDto, Product>();
        CreateMap<UpdateProductDto, Product>();
        CreateMap<CreateGiftCardDto, GiftCard>();
        CreateMap<UpdateGiftCardDto, GiftCard>();
        CreateMap<CreateEmployeeDto, Employee>();
        CreateMap<UpdateEmployeeDto, Employee>();

        // Employee -> EmployeeDto
        CreateMap<Employee, EmployeeDto>();

        // ServiceCategory -> ServiceCategoryDto
        CreateMap<ServiceCategory, ServiceCategoryDto>()
            .ForMember(d => d.ServiceCount, o => o.MapFrom(s => s.Services.Count))
            .ForMember(d => d.Services, o => o.MapFrom(s => s.Services));

        // Service -> ServiceCategoryServiceDto (simplified for category listing)
        CreateMap<Service, ServiceCategoryServiceDto>();

        // Service -> ServiceDto
        CreateMap<Service, ServiceDto>()
            .ForMember(d => d.ServiceCategoryName, o => o.MapFrom(s => s.ServiceCategory.Name))
            .ForMember(d => d.AverageRating, o => o.MapFrom(s =>
                s.Reviews.Any() ? s.Reviews.Average(r => r.Rating) : 0))
            .ForMember(d => d.ReviewCount, o => o.MapFrom(s => s.Reviews.Count))
            .ForMember(d => d.Images, o => o.MapFrom(s =>
                s.Images.OrderBy(i => i.DisplayOrder)));

        // ServiceImage -> ServiceImageDto
        CreateMap<ServiceImage, ServiceImageDto>();

        // Appointment -> AppointmentDto
        CreateMap<Appointment, AppointmentDto>()
            .ForMember(d => d.CustomerFirstName, o => o.MapFrom(s => s.Customer.FirstName))
            .ForMember(d => d.CustomerLastName, o => o.MapFrom(s => s.Customer.LastName))
            .ForMember(d => d.CustomerEmail, o => o.MapFrom(s => s.Customer.Email))
            .ForMember(d => d.CustomerPhone, o => o.MapFrom(s => s.Customer.PhoneNumber))
            .ForMember(d => d.ServiceName, o => o.MapFrom(s => s.Service.Name))
            .ForMember(d => d.ServiceCategoryName, o => o.MapFrom(s => s.Service.ServiceCategory.Name))
            .ForMember(d => d.EmployeeName, o => o.MapFrom(s =>
                s.Employee != null ? $"{s.Employee.FirstName} {s.Employee.LastName}" : null))
            .ForMember(d => d.DepositAmount, o => o.MapFrom(s =>
                Math.Round(s.PriceAtBooking * 0.30m, 2)));

        // Customer -> CustomerDto
        CreateMap<Customer, CustomerDto>()
            .ForMember(d => d.AppointmentCount, o => o.MapFrom(s => s.Appointments.Count))
            .ForMember(d => d.OrderCount, o => o.MapFrom(s => s.Orders.Count));

        // Product -> ProductDto
        CreateMap<Product, ProductDto>()
            .ForMember(d => d.ProductCategoryName, o => o.MapFrom(s => s.ProductCategory.Name))
            .ForMember(d => d.Images, o => o.MapFrom(s => s.Images));

        // ProductImage -> ProductImageDto
        CreateMap<ProductImage, ProductImageDto>();

        // GiftCard -> GiftCardDto
        CreateMap<GiftCard, GiftCardDto>();

        // Order -> OrderDto
        CreateMap<Order, OrderDto>()
            .ForMember(d => d.CustomerName, o => o.MapFrom(s => s.Customer.FirstName + " " + s.Customer.LastName))
            .ForMember(d => d.Items, o => o.MapFrom(s => s.Items));

        // OrderItem -> OrderItemDto
        CreateMap<OrderItem, OrderItemDto>();

        // Training -> TrainingDto
        CreateMap<Training, TrainingDto>()
            .ForMember(d => d.TrainingDates, o => o.MapFrom(s => s.TrainingDates));

        // TrainingDate -> TrainingDateDto
        CreateMap<TrainingDate, TrainingDateDto>();

        // TrainingRequest -> TrainingRequestDto
        CreateMap<TrainingRequest, TrainingRequestDto>()
            .ForMember(d => d.TrainingName, o => o.MapFrom(s => s.Training.Name));

        // Review -> ReviewDto
        CreateMap<Review, ReviewDto>()
            .ForMember(d => d.CustomerName, o => o.MapFrom(s => s.Customer.FirstName + " " + s.Customer.LastName));

        // ContactRequest -> ContactRequestDto
        CreateMap<ContactRequest, ContactRequestDto>();
    }
}
