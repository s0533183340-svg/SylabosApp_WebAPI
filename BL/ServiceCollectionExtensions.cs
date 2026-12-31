using DAL;
using Microsoft.Extensions.DependencyInjection;

namespace BL
{
    // כל הרישומים ל-DI של DAL, BL ו-AutoMapper.
    // הם נמצאים כאן כדי ששכבת ה-API לא תצטרך להכיר את DAL ואת Entities
    public static class ServiceCollectionExtensions
    {
        public static IServiceCollection AddLibraryServices(this IServiceCollection services)
        {
            services.AddAutoMapper(cfg => { }, typeof(MappingProfile));

            services.AddScoped<ILibraryBookDAL, LibraryBookDAL>();
            services.AddScoped<ILibrarySubjectDAL, LibrarySubjectDAL>();
            services.AddScoped<IUserDAL, UserDAL>();
            services.AddScoped<ILoanDAL, LoanDAL>();
            services.AddScoped<IReservationDAL, ReservationDAL>();

            services.AddScoped<ILibraryBookBL, LibraryBookBL>();
            services.AddScoped<ILibrarySubjectBL, LibrarySubjectBL>();
            services.AddScoped<IUserBL, UserBL>();
            services.AddScoped<ILoanBL, LoanBL>();
            services.AddScoped<IReservationBL, ReservationBL>();

            return services;
        }
    }
}
