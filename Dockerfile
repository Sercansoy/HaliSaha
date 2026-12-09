# ---- 1. AŞAMA: Derleme ----
# İçinde .NET SDK olan bir kutu al (derleyici burada)
FROM mcr.microsoft.com/dotnet/sdk:10.0 AS build
WORKDIR /src

# Kaynak kodları kutunun içine kopyala
COPY src/ src/

# API'yi derle ve çıktıyı /app klasörüne koy
RUN dotnet publish src/HaliSaha.Api/HaliSaha.Api.csproj -c Release -o /app

# ---- 2. AŞAMA: Çalıştırma ----
# Sadece çalıştırıcı olan, daha küçük bir kutu al (derleyici yok)
FROM mcr.microsoft.com/dotnet/aspnet:10.0
WORKDIR /app

# 1. aşamada derlenen dosyaları buraya kopyala
COPY --from=build /app .

# API'nin dinlediği port
EXPOSE 8080

# Kutu açılınca bu komutu çalıştır
ENTRYPOINT ["dotnet", "HaliSaha.Api.dll"]