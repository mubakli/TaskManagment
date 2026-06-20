# DevTaskManagement

ASP.NET Core Web API icin katmanli baslangic projesi.

## Calistirma

Once .NET 10 SDK kurulu oldugundan emin olun:

```bash
dotnet --version
```

Bu makinede SDK `/Users/muhammetburakasarcikli/.dotnet/dotnet` altinda gorunuyor. `dotnet` komutu terminalde bulunamazsa PATH'e ekleyin:

```bash
export PATH="$HOME/.dotnet:$PATH"
```

Ardindan:

```bash
cd DevTaskManagement.sln
dotnet restore
dotnet run --project DevTaskManagementApi
```

API varsayilan olarak `http://localhost:5142` adresinde calisir.

Swagger UI development ortaminda `http://localhost:5142/swagger` adresinde acilir.

## Endpointler

- `GET /`
- `GET /api/tasks`
- `GET /api/tasks?isCompleted=true`
- `GET /api/tasks/{id}`
- `POST /api/tasks`
- `PUT /api/tasks/{id}`
- `PATCH /api/tasks/{id}/completion`
- `DELETE /api/tasks/{id}`
- `GET /health`

Veriler MVP kapsamında bellekte tutulur; uygulama yeniden başladığında sıfırlanır.

## Nuxt frontend

Backend çalışırken ikinci bir terminalde:

```bash
cd DevTaskManagement.Web
npm install
npm run dev
```

Arayüz `http://localhost:3000` adresinde açılır. API farklı bir adreste çalışıyorsa
`.env.example` dosyasını `.env` adıyla kopyalayıp `NUXT_PUBLIC_API_BASE` değerini değiştirin.
