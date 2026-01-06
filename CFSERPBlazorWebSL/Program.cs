using CFSERPBlazorWebSL.Api.Helpers.SocialMedia;
using CFSERPBlazorWebSL.Api.Services.SocialMedia.Meta.Facebook;
using CFSERPBlazorWebSL.Api.Services.SocialMedia.Meta.Instagram;
using CFSERPBlazorWebSL.Api.Services.SocialMedia.Meta.Messenger;
using CFSERPBlazorWebSL.Api.Services.SocialMedia.Meta.MetaAuth;
using CFSERPBlazorWebSL.Api.Services.SocialMedia.Meta.Webhook;
using CFSERPBlazorWebSL.Api.Services.SocialMedia.Twitter;
using Scalar.AspNetCore;

namespace CFSERPBlazorWebSL
{
    public class Program
    {
        public static void Main(string[] args)
        {
            var builder = WebApplication.CreateBuilder(args);

            // Add services to the container.

            builder.Services.AddControllers();
            // Learn more about configuring OpenAPI at https://aka.ms/aspnet/openapi
            builder.Services.AddOpenApi();
            builder.Services.AddHttpClient();
            builder.Services.AddScoped<IR_Twitter_Service, R_Twitter_Service>();
            builder.Services.AddHttpClient<IR_Facebook_Service, R_Facebook_Servicecs>();
            builder.Services.AddHttpClient<MetaTokenHelper>();

            builder.Services.AddHttpClient<IR_Instagram_Service, R_Instagram_Service>();

            builder.Services.AddHttpClient<IR_Messenger_Service, R_Messenger_Service>();

            builder.Services.AddHttpClient<IR_MetaAuth_Service, R_MetaAuth_Service>();
            builder.Services.AddHttpClient<IR_Webhook_Service, R_Webhook_Service>();




            var app = builder.Build();

            // Configure the HTTP request pipeline.
            if (app.Environment.IsDevelopment())
            {
                app.MapOpenApi();
                app.MapScalarApiReference();
            }

            app.UseHttpsRedirection();

            app.UseAuthorization();


            app.MapControllers();

            app.Run();
        }
    }
}
