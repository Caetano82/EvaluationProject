using System.Reflection;
using AutoMapper;
using FluentValidation;
using MediatR;
using Microsoft.Extensions.DependencyInjection;
using Ambev.DeveloperEvaluation.Application.Sales.Mapping;
using Ambev.DeveloperEvaluation.Application.Sales.Validators;

namespace Ambev.DeveloperEvaluation.Application.Sales.Registration
{
    public static class SalesModule
    {
        public static IServiceCollection AddSalesModule(this IServiceCollection services)
        {
            var asm = Assembly.GetExecutingAssembly();
            services.AddAutoMapper(typeof(SaleProfile).Assembly);
            services.AddValidatorsFromAssemblyContaining<CreateSaleValidator>();
            services.AddMediatR(cfg => cfg.RegisterServicesFromAssembly(asm));
            return services;
        }
    }
}