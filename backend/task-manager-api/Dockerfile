FROM mcr.microsoft.com/dotnet/sdk:10.0 AS build
WORKDIR /tm-api
# Copy everything
COPY . ./
# RUN dotnet clean
# RUN rm -rf bin obj
# Restore as distinct layers
# RUN dotnet restore task-manager-api.csproj
# Build and publish a release
RUN dotnet publish -o out
CMD ["tail", "-f", "/dev/null"]

# Build runtime image
FROM mcr.microsoft.com/dotnet/aspnet:10.0
WORKDIR /tm-api
COPY --from=build /tm-api/out .
ENTRYPOINT ["dotnet", "task-manager-api.dll"]