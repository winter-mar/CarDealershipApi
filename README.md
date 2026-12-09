# Web-technologies
**Studies project. 5 semestr.**
**Winter Maria IVT-243**

Общая задача для всех ЛР состоит в разработке веб приложения сети салонов
по автомобилям.

## Lab 1
Для начала нужно создать базу данных для нашего проекта и заполнить
её датасетом из файла.

1) Создать и заполнить данными из исходного json файла БД с одной
таблицей, у каждого объекта должен быть уникальный первичный
ключи.

* Заполнение данных должно быть автоматическим при помощи
консольного приложения на языке программирования на выбор

## Решение лабораторной работы
1. В данной лабораторной работе будет использоваться реляционная СУБД `SQLite`
2. Язык программирования выбран `Python`

## Преимущества использования SQLite
- Не требует установки и настройки отдельного сервера
- Данные хранятся в одном файле `car_dealership.db`
- Легко переносится между системами
- Идеально подходит для выполнения данной небольшой лабораторной работы

## Lab 2 Связывание таблиц и отношение "один-ко-многим"
Нужно импортировать автомобильных Дилеров и связать их с автомобилями.
Связь один ко многим, т.к. у одного дилера может быть много машин.

## Схема связи 
1. Связь `один-ко-многим`
2. Один дилер может иметь много машин
3. Одна машина принадлежит одному дилеру
4. Связь через поле `dealer_id` в таблице `cars`(внешний ключ)

## Lab 3 Web API. REST. Получение данных
1. Создайте проект Web API, подключите Swagger и убедитесь, что приложение запускается, а страница Swagger открывается.
2. Перенесите в проект классы предметной области из предыдущих работ.
3. Опишите интерфейсы и классы доступа к данным для автомобилей и дилеров.
4. Добавьте контроллер автомобилей с методом, возвращающим все автомобили.
5. Добавьте в него метод, возвращающий один автомобиль по идентификатору.
6. Добавьте контроллер дилеров с теми же двумя методами.
7. Обеспечьте ответ 404 на запрос несуществующего идентификатора в обоих контроллерах.
8. Проверьте все четыре метода через Swagger или Postman и приведите результаты в отчёте.

## Решение лабораторной работы 
1. Был осуществлен переод с `Python` на `C#` из за более тесной интеграции с платформой .NET. Остались только python-скрипты для создания БД (db_relations.py, db_setup.py, main.py)
2. Был создан проект ASP.NET Core Web API. Создана папка "CarDealershipApi" со всеми файлами 
```
dotnet new webapi -n CarDealershipApi
```
3. В файле `Program.cs` добавлены строки, которые подключают `Swagger`.
4. После запуска проекта
```
dotnet run
```
Проект поднимется на порту из launchSettings.json:
* HTTP: http://localhost:5131
* HTTPS: https://localhost:7277

Проверка работы осущетсвялется по SwaggerUI:
```
http://localhost:5131/swagger
```
Там показаны 4 эндпоинта:
* GET /api/cars
* GET /api/cars/{id}
* GET /api/dealers
* GET /api/dealers/{id}

По всем эндпоинтам код 200, значит все работает

5. Директория проекта на данный момент
``` 
CarDealershipApi/
├── Controllers/
│   ├── CarsController.cs
│   └── DealersController.cs
├── data/
│   └── car_dealership.db
├── json/
│   ├── cars.json
│   └── dillers.json
├── Models/
│   ├── Car.cs
│   └── Dealer.cs
├── Properties/
│   ├── launchSettings.json
├── Repositories/
│   ├── ICarRepository.cs
│   ├── IDealerRepository.cs
│   ├── CarRepository.cs
│   └── DealerRepository.cs
├── appsettings.Development.json
├── appsettings.json
├── CarDealershipApi.csproj
├── CarDealershipApi.http
├── db_relations.py
├── db_setup.py
├── main.py
└──  Program.cs
```

## Lab 4 Web API. REST. Изменение данных
1. Опишите класс входных данных автомобиля с атрибутами проверки: обязательные строковые поля допустимые диапазоны года, мощности и цены.
2. Добавьте в интерфейс и класс доступа к данным методы добавления, замены и удаления автомобиля.
3. Добавьте в контроллер автомобилей методы POST, PUT и DELETE.
4. Обеспечьте ответ 404 при замене и удалении несуществующей записи.
5. Добавьте те же три метода для дилеров.
6. Обработайте удаление дилера, у которого есть автомобили, и добавление автомобиля со ссылкой на несуществующего дилера. Выбранное поведение обоснуйте в отчёте.
7. Проверьте все методы через Swagger или Postman, включая запросы с некорректными данными и несуществующими идентификаторами, и приведите результаты в отчёте.

## Решение лабораторной работы 
1. Создаем папку DTOs и файл CarInput.cs. Используем Data-Annotations - ASP.NET Core автоматически вернёт 400 Bad Request с описанием ошибок при невалидной модели (благодаря [ApiController])/.
2. Аналогично создаем файл DealerInput.cs для дилера.
3. Были расширены интерфейсы и репозитории:
   * ICarRepository.cs - CarRepository.cs
   * IDealerRepository.cs - DealerRepository.cs
4. Контроллер автомобилей с POST/PUT/DELETE
   * CarsController.cs
5. Контроллер диллеров с POST/PUT/DELETE
   * DealersController.cs

6. Директория проекта на данный момент
``` 
CarDealershipApi/
├── Controllers/
│   ├── CarsController.cs
│   └── DealersController.cs
├── data/
│   └── car_dealership.db
├── DTOs/
│   ├── CarInput.cs
│   └── DealerInput.cs
├── json/
│   ├── cars.json
│   └── dillers.json
├── Models/
│   ├── Car.cs
│   └── Dealer.cs
├── Properties/
│   ├── launchSettings.json
├── Repositories/
│   ├── ICarRepository.cs
│   ├── IDealerRepository.cs
│   ├── CarRepository.cs
│   └── DealerRepository.cs
├── appsettings.Development.json
├── appsettings.json
├── CarDealershipApi.csproj
├── CarDealershipApi.http
├── db_relations.py
├── db_setup.py
├── main.py
└── Program.cs
```
7. Проверка через Swagger
   * Запрос POST/api/cars с некорректным телом:
  ```
     {
  "firm": "",
  "model": "Camry",
  "year": 1800,
  "power": 0,
  "color": "",
  "price": -5
  }
  ```
  Responses 400 Bad Request:
  <img width="881" height="600" alt="Screenshot_20" src="https://github.com/user-attachments/assets/79a1ce7e-322f-44ed-924b-882a74f97a5b" />

  * Создание автомобиля (успешное создание):
  ```
  {
    "firm": "Toyota",
    "model": "Corolla",
    "year": 2022,
    "power": 140,
    "color": "White",
    "price": 22000,
    "dealerId": 1
  }
  ```
  Responses 201 Created:
  <img width="878" height="369" alt="Screenshot_21" src="https://github.com/user-attachments/assets/8a827609-eb19-4a7e-9c2d-7570628e5279" />

  * Создание автомобиля со ссылкой на несуществующего диллера:
  ```
  {
    "firm": "Toyota",
    "model": "Corolla",
    "year": 2022,
    "power": 140,
    "color": "White",
    "price": 22000,
    "dealerId": 99999999
  }
  ```
  Responses 400 Bad Request:
  <img width="889" height="399" alt="Screenshot_22" src="https://github.com/user-attachments/assets/0cd6b7f0-80ba-4cd2-acf4-9cbaa8490544" />
  
  *Замена автомобиля
   ```
   {
    "id": 1,
    "firm": "Toyota",
    "model": "Corolla",
    "year": 2023,
    "power": 150,
    "color": "Black",
    "price": 24000,
    "dealerId": 2
  }
  ```
  Responses 200 ОК с обновленным объектом:
  <img width="892" height="385" alt="Screenshot_23" src="https://github.com/user-attachments/assets/90cac1bc-8c98-4d01-8a82-bef996bd11ae" />

  *Замена несуществующего автомобиля:
   ```
   {
    "id": 66666666,
    "firm": "Toyota",
    "model": "Corolla",
    "year": 2023,
    "power": 150,
    "color": "Black",
    "price": 24000,
    "dealerId": 2
  }
  ```
  Responses 400 Not Found:
  <img width="882" height="355" alt="Screenshot_24" src="https://github.com/user-attachments/assets/a36ce49f-cf64-4874-bc57-f6c5e96ed993" />

  *Удаление автомобиля (id: 61):
  Responses 204 No Content:
  <img width="891" height="727" alt="Screenshot_26" src="https://github.com/user-attachments/assets/3a9484b0-51a4-48ac-a01a-7752f2135c6c" />

  При повторном удалении выдается ответ "404 Not Found":
  <img width="870" height="871" alt="Screenshot_27" src="https://github.com/user-attachments/assets/0c891a9a-4a4d-4079-b68f-b432a31a5dd8" />

  *Создание дилера:
  ```
  {
  "id": 38
  "name": "AutoTest",
  "city": "Минск",
  "address": "ул. Тестовая, 1",
  "area": "Центральный",
  "rating": 4.7
  }
  ```
  Responses 201 Created:
  <img width="883" height="390" alt="Screenshot_28" src="https://github.com/user-attachments/assets/f16c75f4-d58b-4d24-89ed-16e2858cf59c" />

  * Попытка удалить дилера с машинами:
  Responses 409 Error: Conflict:
  <img width="872" height="558" alt="Screenshot_29" src="https://github.com/user-attachments/assets/b06aae04-33b3-4c0c-b078-a4fd5b588c2b" />

  * Удаление дилера без машины ("id": 39):
  Responses 204 No Content:
  <img width="888" height="402" alt="Screenshot_30" src="https://github.com/user-attachments/assets/c012d742-5456-4a6a-b64b-165879fe7829" />
  При повторном удалении выдается ответ "404 Not Found":
  <img width="892" height="448" alt="Screenshot_31" src="https://github.com/user-attachments/assets/5a8623ea-c23b-429c-81b6-25211b26618b" />

Запуск GitBash:
```
dotnetn run
```

Проверка работы осущетсвялется по SwaggerUI:
```
http://localhost:5131/swagger
```


## Lab 5 Работа с шинами событий. Docker/ RabbitMQ
1. Разверните RabbitMQ из образа Docker и откройте его веб-интерфейс.
2. Опишите класс, отправляющий сообщение в точку обмена cars_events_exchange, связанную с очередью cars_events_queue.
3. Убедитесь, что контроллер автомобилей работает с классом доступа к данным через интерфейс; если это не так, выделите интерфейс.
4. Реализуйте обёртку над этим классом по паттерну «Декоратор», добавляющую отправку событий.
5. Обеспечьте отправку событий CREATE, UPDATE и DELETE при соответствующих операциях с автомобилями.
6. Выполните три запроса к API и покажите накопленные сообщения в веб-интерфейсе RabbitMQ.
7. Приведите в отчёте текст одного сообщения каждого типа.

## Решение лабораторной работы 
1. Запуск Docker на компьютере
  Были добавлены файлы Docker и docker-compose.yaml для работы с container и docker
   ```
   dotnet compose up --build
   ```
   <img width="690" height="389" alt="Screenshot_4" src="https://github.com/user-attachments/assets/a054b345-1419-4c36-93aa-06716a41109c" />

   Создана новая папка Events, в нее добавлен файлы CarEvents.cs, IEventPublisher.cs, RabbitMqEventPublisher.cs
  Также, в папку Repositories добавлен файл EventPublishingCarRepository.cs
  Дополнен файл Program.cs

2. Пакет NuGet
  ```
  dotnet add package RabbitMQ.Client
  ```
  Открылся Веб-интерфейс по ссылке: http://localhost:15672/#/
  логин/пароль: guest guest
  <img width="944" height="484" alt="Screenshot_2" src="https://github.com/user-attachments/assets/4346d7e4-0dfa-43d2-b988-604941d58254" />  

3. Проверка по 6 пункту из лабораторной работы:
  Создаем 3 запроса
  * UPDATE
  ```
    curl -X POST http://localhost:8080/api/cars \
    -H "Content-Type: application/json" \
    -d '{"firm":"Toyota","model":"Camry","year":2018,"power":178,"color":"Red","price":25000}  '
  ```
  <img width="615" height="82" alt="Screenshot_5" src="https://github.com/user-attachments/assets/58e56200-2398-4946-a806-5c73d2df6329" />

 * UPDATE, но id из ответа CREATE 
  ```
    curl -X PUT http://localhost:8080/api/cars/1 \
    -H "Content-Type: application/json" \
    -d   '{"firm":"Toyota","model":"Camry","year":2019,"power":180,"color":"Blue","price":26000  }'
  ```
  <img width="630" height="72" alt="Screenshot_6" src="https://github.com/user-attachments/assets/beb46365-6b4c-4f49-93cf-a25372a07744" />

  * DELETE
  ```
    curl -X DELETE http://localhost:8080/api/cars/1
  ```
  <img width="370" height="56" alt="Screenshot_7" src="https://github.com/user-attachments/assets/d7dc2da5-ae05-47a8-9ff2-2c7d0f1e55eb" />

## Lab 6 Разработка Web UI. JabaScript


## Рабочие заметки 
Swagger
В коде конечная точка /weatherforecast не требует авторизации, но точки подключения Swagger требуют.

Следующий Curl передает маркер для проверки конечной JWT точки пользовательского интерфейса Swagger:
```
curl -i -H "Authorization: Bearer {TOKEN}" https://localhost:{PORT}/swagger/v1/swagger.json
```
