# ---------- 第一段：建置 ----------
# 用包含完整開發工具（SDK）的映像檔來編譯程式。
FROM mcr.microsoft.com/dotnet/sdk:10.0 AS build
WORKDIR /src

# 先只複製專案檔並還原套件。只要專案檔沒變，下次建置這一步會直接用快取，快很多。
COPY LibraryApi/Week11.Deploy.csproj LibraryApi/
RUN dotnet restore LibraryApi/Week11.Deploy.csproj

# 再複製其餘的程式碼並發行。
COPY LibraryApi/ LibraryApi/
RUN dotnet publish LibraryApi/Week11.Deploy.csproj -c Release -o /app --no-restore

# ---------- 第二段：執行 ----------
# 只包含執行需要的東西，映像檔小很多，也不會把原始碼帶進去。
FROM mcr.microsoft.com/dotnet/aspnet:10.0
WORKDIR /app
COPY --from=build /app .

ENV ASPNETCORE_URLS=http://+:8080
EXPOSE 8080

ENTRYPOINT ["dotnet", "Week11.Deploy.dll"]
