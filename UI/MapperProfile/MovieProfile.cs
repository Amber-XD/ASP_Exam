using AutoMapper;
using Domain.Models;
using Bll.DTO;
using UI.Contracts;

namespace UI.MapperProfile
{
    public class MovieProfile : Profile
    {
        public MovieProfile()
        {
            CreateMap<Movie, MovieResponse>();
            CreateMap<MovieDto, Movie>();
            CreateMap<MovieDto, MovieResponse>();

            CreateMap<CreateMovieRequest, Movie>();
            CreateMap<UpdateMovieRequest, Movie>();

            CreateMap<CreateMovieCommentRequest, MovieComment>();
            CreateMap<UpdateMovieCommentRequest, MovieComment>();
            CreateMap<MovieComment, MovieCommentResponse>();

            CreateMap<MovieSession, MovieSessionDto>()
                .ForMember(
                    dest => dest.MovieName,
                    opt => opt.MapFrom(src => src.Movie.Name));

            CreateMap<CreateMovieSessionRequest, MovieSession>();
            CreateMap<UpdateMovieSessionRequest, MovieSession>();

            CreateMap<MovieSessionDto, MovieSessionResponse>();

            CreateMap<SubscriptionPlan, SubscriptionPlanResponse>()
                .ForMember(
                    dest => dest.Tier,
                    opt => opt.MapFrom(src => src.Tier.ToString()));

            CreateMap<UserSubscription, UserSubscriptionResponse>()
                .ForMember(
                    dest => dest.PlanName,
                    opt => opt.MapFrom(src => src.SubscriptionPlan.Name))
                .ForMember(
                    dest => dest.Tier,
                    opt => opt.MapFrom(src => src.SubscriptionPlan.Tier.ToString()))
                .ForMember(
                    dest => dest.IsActive,
                    opt => opt.MapFrom(src => src.EndsAtUtc > DateTime.UtcNow));


            CreateMap<Movie, AccessibleMovieResponse>()
                .ForMember(
                    dest => dest.RequiredSubscriptionTier,
                    opt => opt.MapFrom(src => src.RequiredSubscriptionTier.ToString()))
                .ForMember(
                    dest => dest.HasAccess,
                    opt => opt.MapFrom(src => true));


        }
    }
}
