using EyeScenceApp.Application.Bases;
using Microsoft.AspNetCore.Mvc;
using System.Net;

namespace EyeScenceApp.API.Helpers
{

    public static class Router
    {
        public const string SingleRoute = "/{Id:GUID}";
        public const string root = "EyeSceneAPI";
        public const string Rule = root + "/";
        public static ObjectResult FinalResponse<T>(Response<T> response)
        {
            switch (response.StatusCode)
            {
                case HttpStatusCode.OK:
                    return new OkObjectResult(response);
                case HttpStatusCode.Created:
                    return new CreatedResult(string.Empty, response);
                case HttpStatusCode.Unauthorized:
                    return new UnauthorizedObjectResult(response);
                case HttpStatusCode.BadRequest:
                    return new BadRequestObjectResult(response);
                case HttpStatusCode.NotFound:
                    return new NotFoundObjectResult(response);
                case HttpStatusCode.Accepted:
                    return new AcceptedResult(string.Empty, response);
                case HttpStatusCode.UnprocessableEntity:
                    return new UnprocessableEntityObjectResult(response);
                default:
                    return new BadRequestObjectResult(response);
            }
        }

        #region  EndPoints-Actor
        public static class Celebirty
        {
            //******** HttpGet ********//
            public const string Prefix = Rule + "celebirty";
            public const string GetById = Prefix + SingleRoute;
            public const string GetAll = Prefix + "/All";
            public const string GetCelebirtyAwards = Prefix + SingleRoute + "/Awards";
            public const string GetCelebirtyWorks = Prefix + SingleRoute + "/Works";
            public const string SearchCelebirtysByName = Prefix + "/Search-Celebirtys/{name}";
            public const string TotalCelebirtys = Prefix + "/Celebirtys-count";
            public const string FilterCelebirtys = Prefix + "/Filter-Celebirtys";

            //******** HttpPost ********//
            public const string CreateCelebirty = Prefix + "/Create";

            //******** HttpPut ********//
            public const string UpdateCelebirty = Prefix + "/Update";

            //******** HttpDelete ********//
            public const string DeleteCelebirty = Prefix + "/Delete" + SingleRoute;


        }


        #endregion

        #region EndPoints-Awards

        public static class Award
        {
            //******** HttpGet ********//
            public const string Prefix = Rule + "Awards";
            public const string GetById = Prefix + SingleRoute;
            public const string GetAll = Prefix + "/All";
            public const string GetAwardsByOrganization = Prefix + "/By-Organization/{organizationName}";
            public const string GetAwardsByCategory = Prefix + "/By-Category/{category}";
            public const string GetAwardByName = Prefix + "/By-Name/{name}";
            public const string TotalAwards = Prefix + "/Awards-count";

            // Digital Content Awards
            public const string GetDigitalContentAwardById = Prefix + "/DigitalContent" + SingleRoute;
            public const string GetAllDigitalContentAwards = Prefix + "/DigitalContent/All";
            public const string GetDigitalContentAwardsByContent = Prefix + "/DigitalContent/By-Content/{digitalContentId}";



            // Celebrity Awards
            public const string GetCelebirtyAwardById = Prefix + "/Celebrity" + SingleRoute;
            public const string GetAllCelebirtyAwards = Prefix + "/Celebrity/All";
            public const string GetAwardsByCelebrity = Prefix + "/Celebrity/By-Celebrity/{celebrityId}";



            //******** HttpPost ********//
            public const string CreateDigitalContentAward = Prefix + "/DigitalContent/Create";
            public const string CreateCelebirtyAward = Prefix + "/Celebrity/Create";
            public const string AddAwardToCelebrity = Prefix + "/Celebrity/Add-To-Celebrity";
            public const string AddAwardToDigitalContent = Prefix + "/DigitalContent/Add-To-Content";

            //******** HttpPut ********//
            public const string UpdateDigitalContentAward = Prefix + "/DigitalContent/Update";
            public const string UpdateCelebirtyAward = Prefix + "/Celebrity/Update";

            //******** HttpDelete ********//
            public const string DeleteDigitalContentAward = Prefix + "/DigitalContent/Delete" + SingleRoute;
            public const string DeleteCelebirtyAward = Prefix + "/Celebrity/Delete" + SingleRoute;
            public const string RemoveAwardFromDigitalContent = Prefix + "/DigitalContent/Remove-From-Content";
            public const string RemoveAwardFromCelebrity = Prefix + "/Celebrity/Remove-From-Celebrity";
        }

        #endregion

        #region  EndPoints-Genres
        public static class Genres
        {
            //******** HttpGet ********//
            public const string Prefix = Rule + "Genres";
            public const string GetById = Prefix + "/{Id:int}";
            public const string GetAll = Prefix + "/All";
            public const string GetDigitalContentsInGenre = Prefix + "/{genreId}/digital-contents";
            public const string GetGenreByName = Prefix + "/{name}";

            //******** HttpPost ********//
            public const string CreateGenre = Prefix + "/Create";

            //******** HttpPut ********//
            public const string UpdateGenre = Prefix + "/Update";

            //******** HttpDelete ********//
            public const string DeleteGenre = Prefix + "/Delete" + "/{Id:int}";

        }
        #endregion

        #region  EndPoints-Favorites
        public static class Favorites
        {
            //******** HttpGet ********//
            public const string Prefix = Rule + "Favorites";
            public const string GetAllFavoritesOfUser = Rule + "user/Favorites/All";
            public const string IsExistinFavorites = Prefix + "/IsExistsInFavoritesList";
            public const string GetByUserId = Prefix + "/User/{userId}";

            //******** HttpPost ********//
            public const string AddToFavoritesList = Rule + "digital-content" + SingleRoute + "/add-to-user-favorites";

            //******** HttpPut ********//


            //******** HttpDelete ********//
            public const string DeleteFromFavoritesList = Prefix + SingleRoute + "/Delete";
            public const string ClearFavorites = Rule + "user/favorites/Clear";

        }
        #endregion

        #region  EndPoints-WatchList
        public static class WatchList
        {
            //******** HttpGet ********//
            public const string Prefix = Rule + "WatchList";
            public const string GetAllForUser = Prefix;
            public const string GetByUserId = Prefix + "/User/{userId}";
            public const string IsInWatchList = Prefix + "/IsExistsInWatchList/{digitalContentId}";

            //******** HttpPost ********//
            public const string AddToWatchList = Rule + "digital-content/{digitalContentId}/add-to-user-watchlist";

            //******** HttpPut ********//


            //******** HttpDelete ********//
            public const string DeleteFromWatchList = Prefix + SingleRoute + "/delete";
            public const string ClearWatchList = Prefix + "/Clear";
        }
        #endregion

        #region  EndPoints-WatchList
        public static class WatchedByUser
        {
            //******** HttpGet ********//
            public const string Prefix = Rule + "watched-by-user";
            public const string GetAllForUser = Prefix;
            public const string GetByUserId = Prefix + "/User/{userId}";

            //******** HttpPost ********//
            public const string AddToWatched = Rule + "digital-content/{digitalContentId}/add-to-user-watched-history";

            //******** HttpPut ********//


            //******** HttpDelete ********//
            public const string DeleteFromWatched = Prefix + SingleRoute + "/delete";

        }
        #endregion

        #region EndPoints-Rates

        public static class Rates
        {
            //******** HttpGet ********//
            public const string Prefix = Rule + "Rates";
            public const string GetAllForUser = Rule + "user/rates";
            public const string GetByUserId = Prefix + "/User/{userId}";
            public const string GetRateById = Prefix + SingleRoute;
            public const string GetRateByDigitalContentId = Rule + "digital-Content" + SingleRoute + "/rates";


            //******** HttpPost ********//
            public const string CreateRate = Prefix + "/add";

            //******** HttpPut ********//
            public const string UpdateRate = Prefix + "/update";
            public const string React = Prefix + SingleRoute + "/react";
            public const string DisReactRate = Prefix + SingleRoute + "/remove-react";
            //******** HttpDelete ********//
            public const string DeleteRate = Prefix + SingleRoute + "/Delete";
            public const string ClearUserRatesList = Rule + "user/rates/Clear";
        }
        #endregion

        #region EndPoints-Documantries
        public static class Documantries
        {
            //******** Base Prefix ********//
            public const string Prefix = Rule + "Documantries";

            //******** HttpGet ********//
            public const string GetDocumantryById = Prefix + SingleRoute;
            public const string GetAll = Prefix + "/All";
            public const string SearchDocumantries = Prefix + "/search-By-Title";
            public const string SearchDocumantriesByCountry = Prefix + "/Filter-by-country";
            public const string GetAllDocumantriesByReleaseYear = Prefix + "/Filter-by-release-year";
            public const string TopRatedDocumantries = Prefix + "/Top-Rated";
            public const string NewReleaseDocumantries = Prefix + "/New-Release";
            public const string GetDocumantriesByGenre = Prefix + "/Genre/{genreId:int}";
            //******** HttpPost ********//
            public const string CreateDocumantry = Prefix + "/Create";

            //******** HttpPut ********//
            public const string UpdateDocumantry = Prefix + "/Update";

            //******** HttpDelete ********//
            public const string DeleteDocumantry = Prefix + "/Delete" + SingleRoute;
        }


        #endregion

        #region EndPoints-Movies
        public static class Movies
        {
            //******** Base Prefix ********//
            public const string Prefix = Rule + "Movies";

            //******** HttpGet ********//
            public const string GetMovieById = Prefix + SingleRoute;
            public const string GetAll = Prefix + "/All";
            public const string SearchMovies = Prefix + "/search-By-Title";
            public const string SearchMoviesByCountry = Prefix + "/Filter-by-country";
            public const string GetAllMoviesByReleaseYear = Prefix + "/Filter-by-release-year";
            public const string TopRatedMovies = Prefix + "/Top-Rated";
            public const string GetMovieCast = Prefix + SingleRoute + "/Cast";
            public const string NewReleaseMovies = Prefix + "/New-Release";
            public const string OrderMoviesByRevenues = Prefix + "/orderd-By-Revenues";
            public const string GetMoviesByGenre = Prefix + "/Genre/{genreId:int}";
            //******** HttpPost ********//
            public const string CreateMovie = Prefix + "/Create";

            //******** HttpPut ********//
            public const string UpdateMovie = Prefix + "/Update";

            //******** HttpDelete ********//
            public const string DeleteMovie = Prefix + "/Delete" + SingleRoute;
        }
        #endregion

        #region EndPoints-Series

        public static class Series
        {
            //******** Base Prefix ********//
            public const string Prefix = Rule + "Series";

            //******** HttpGet ********//
            public const string GetAll = Prefix + "/All";
            public const string GetById = Prefix + SingleRoute;
            public const string GetByTitle = Prefix + "/ByTitle/{title}";
            public const string SearchSeriesByCountry = Prefix + "/Filter-by-country";
            public const string GetAllSeriesByReleaseYear = Prefix + "/Filter-by-release-year";
            public const string TopRatedSeries = Prefix + "/Top-Rated";
            public const string NewReleaseSeries = Prefix + "/New-Release";
            public const string GetSeriesByGenre = Prefix + "/Genre/{genreId:int}";
            public const string GetSeriesEpisodes = Prefix + SingleRoute + "/Episodes";
            public const string GetEpisodeId = "/Episode" + SingleRoute;
            public const string GetSeriesEpisodesInSeason = Prefix + SingleRoute + "/Episodes/{seasonNum}";
            public const string GetNewRealse = Prefix + "/New-Release-Series";
            public const string GetTopRated = Prefix + "/TopRated";

            //******** HttpPost ********//
            public const string CreateSeries = Prefix + "/Create";
            public const string AddEpisode = Prefix + "/AddEpisode";

            //******** HttpPut ********//
            public const string UpdateSeries = Prefix + SingleRoute + "/Update";
            public const string UpdateEpisode = Rule + "Episode" + SingleRoute + "/Update";

            //******** HttpDelete ********//
            public const string DeleteSeries = Prefix + SingleRoute + "/Delete";
            public const string DeleteEpisode = Rule + "Episode" + SingleRoute + "/Delete";
        }


        #endregion

        #region EndPoints-DigitalContent
        public static class DigitalContents
        {
            //******** Base Prefix ********//
            public const string Prefix = Rule + "DigitalContents";

            //******** HttpGet ********//
            public const string GetAll = Prefix + "/All";
            public const string GetById = Prefix + SingleRoute;
            public const string Search = Prefix;
            public const string Similars = Prefix + SingleRoute + "/similar";
            public const string SemanticSearch = Prefix + "/semantic-search";
            public const string Filter = Prefix + "/Filter";
            public const string GetByTitle = Prefix + "/ByTitle/{title}";
            public const string GetDigitalContentAwards = Prefix + "/Awards";
            public const string GetTopRated = Prefix + "/top-rated";
            public const string GetTrending = Prefix + "/trending";
            public const string GetNewRealse = Prefix + "/new-realse";
            public const string GetForUser = Prefix + "/for-user";
            public const string TrackClick = Rule + "digital-content" + SingleRoute + "/track-click";
            public const string GetTopRatedInGenre = Rule + "genre" + "/{genreId}" + "/digital-content/top-rated";
            public const string GetCrewAndCast = Prefix + SingleRoute + "/crew-and-cast";

            //******** HttpPost ********//
            public const string AddActorToDigitalContentCast = Prefix + SingleRoute + "/Add-Cast-member" + "/{actorId:GUID}";
            public const string AddCrewMemberToDigitalContent = Prefix + SingleRoute + "/Add-Crew-member" + "/{crewId:GUID}";
            public const string AddGenreToDigitalContent = Prefix + SingleRoute + "/Add-Genre" + "/{genreId:int}";
            public const string AddAwardToDigitalContent = Prefix + "/Add-Award";

            //******** HttpPut ********//


            //******** HttpDelete ********//
            public const string Delete = Prefix + SingleRoute + "/Delete";
            public const string RemoveDigitalContentAward = Prefix + SingleRoute + "/Rempve-Award" + "{awardId}";
            public const string RemoveActor = Prefix + SingleRoute + "/Remove-Cast-member" + "/{actorId:GUID}";
            public const string RemoveAward = Prefix + SingleRoute + "/Remove-Award" + "/{awardId:GUID}";
            public const string RemoveCrewMember = Prefix + SingleRoute + "/Remove-Crew-member" + "/{crewId:GUID}";
            public const string RemoveGenre = Prefix + SingleRoute + "/Remove-Genre" + "/{genreId:int}";
        }

        #endregion

        #region EndPoints-Users
        public static class UserAccount
        {
            public const string Prefix = Rule + "User";
            public const string GetById = Prefix + "/{userId}";
            public const string GetAllUsers = Prefix + "/All-Users";
            public const string GetAllAdmins = Prefix + "/All-Admins";
            public const string GetByEmail = Prefix + "/Email/{email}";
            public const string GetByUsername = Prefix + "/Username/{username}";
            public const string GetByPhoneNumber = Prefix + "/PhoneNumber/{phoneNumber}";
            public const string GetUserRoles = Prefix + SingleRoute + "/Roles";
            public const string GetUserClaims = Prefix + SingleRoute + "/Claims";

            //******** HttpPost ********//
            public const string RegisterUser = Prefix + "/Register-User";
            public const string RegisterAdmin = Prefix + "/Register-Admin";
            //******** HttpPut ********//
            public const string UpdateUser = Prefix + "/Update";
            public const string UpdatePrivacySettings = "UpdatePrivacySettings";
            //******** HttpDelete ********//
            public const string DeleteUser = Prefix + "/Delete" + SingleRoute;

        }
        #endregion

        #region   EndPoints-Authentication

        public static class Authentication
        {
            public const string Prefix = Rule + "Authentication";
            public const string Login = Prefix + "/Login";
            public const string FacebookLogin = Prefix + "/FacebookLogin";
            public const string ConfirmEmail = Prefix + "/Confirm-Email";
            public const string ForgotPassword = Prefix + "/Forgot-Password";
            public const string ConfirmResetPasswordCode = Prefix + "/Confirm-Reset-Password-Code";
            public const string ChangePassword = Prefix + "/Change-Password";
            public const string SendResetCode = Prefix + "/Send-Reset-Code";
            public const string ResetPassword = Prefix + "/Reset-Password";
            public const string RefreshToken = Prefix + "/Refresh-Token";
            public const string Logout = Prefix + "/logout";
        }
        #endregion


        #region Department-Endpoints
        public static class Department
        {

            public const string Prefix = Rule + "departments";
            public const string GETALL = Prefix;
            public const string GETBYID = Prefix + SingleRoute;
            public const string GetRoles = Prefix + SingleRoute + "/roles";
        }
        #endregion
    }
}
