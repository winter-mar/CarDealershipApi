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
  
  <img width="582" height="386" alt="Screenshot_1" src="https://github.com/user-attachments/assets/a3f45a1a-639c-4dc5-bfbe-59f1dc2ea967" />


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
  
  <img width="371" height="301" alt="Screenshot_1" src="https://github.com/user-attachments/assets/0ea3427a-b9bc-4aea-92a2-73fff7eba93c" />

  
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
  
 <img width="482" height="321" alt="Screenshot_5" src="https://github.com/user-attachments/assets/45e7524f-cb00-4766-bea1-83fededf7935" />

  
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

  <img width="340" height="336" alt="Screenshot_7" src="https://github.com/user-attachments/assets/c9e408dd-f965-4150-8c91-9abb080221c4" />

  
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

  <img width="493" height="297" alt="Screenshot_6" src="https://github.com/user-attachments/assets/287e1014-b1f5-4c44-ad31-166b85e26d67" />


  *Удаление автомобиля (id: 61):
  Responses 204 No Content:

  <img width="322" height="277" alt="Screenshot_1" src="https://github.com/user-attachments/assets/d873caa8-8624-43e6-9190-da47765c9fd8" />


  При повторном удалении выдается ответ "404 Not Found":

  <img width="494" height="350" alt="Screenshot_2" src="https://github.com/user-attachments/assets/679d8b90-4af8-445d-ba0b-d1c5198aded8" />

  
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
  <img width="458" height="478" alt="Screenshot_4" src="https://github.com/user-attachments/assets/4de21f15-0c6d-4e99-87c7-e9b3d0745c19" />


  * Удаление дилера без машины ("id": 69):
  Responses 204 No Content:
  <img width="425" height="436" alt="Screenshot_2" src="https://github.com/user-attachments/assets/45edbdf0-eb86-4a6e-9597-137a1a287e50" />

  При повторном удалении выдается ответ "404 Not Found":
  
  <img width="428" height="476" alt="Screenshot_3" src="https://github.com/user-attachments/assets/0f317391-6a3b-4af6-a256-3c34278864d5" />


Запуск Powershell:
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
  <img width="690" height="389" alt="Screenshot_4" src="https://github.com/user-attachments/assets/3fcfe937-d565-4d05-a346-1aae0137418c" />


   Создана новая папка Events, в нее добавлен файлы CarEvents.cs, IEventPublisher.cs, RabbitMqEventPublisher.cs
  Также, в папку Repositories добавлен файл EventPublishingCarRepository.cs
  Дополнен файл Program.cs

2. Пакет NuGet
  ```
  dotnet add package RabbitMQ.Client
  ```
  Открылся Веб-интерфейс по ссылке: http://localhost:15672/#/
  логин/пароль: guest guest
  <img width="944" height="484" alt="Screenshot_2" src="https://github.com/user-attachments/assets/38598a98-08b7-4d82-9ad9-254b263bc7c0" />


3. Проверка по 6 пункту из лабораторной работы:
  Создаем 3 запроса
  * UPDATE
  ```
    curl -X POST http://localhost:8080/api/cars \
    -H "Content-Type: application/json" \
    -d '{"firm":"Toyota","model":"Camry","year":2018,"power":178,"color":"Red","price":25000}  '
  ```
  <img width="615" height="82" alt="Screenshot_5" src="https://github.com/user-attachments/assets/c1e2e8bd-3367-49e4-b8f7-7361893ae75c" />


 * UPDATE, но id из ответа CREATE 
  ```
    curl -X PUT http://localhost:8080/api/cars/1 \
    -H "Content-Type: application/json" \
    -d   '{"firm":"Toyota","model":"Camry","year":2019,"power":180,"color":"Blue","price":26000  }'
  ```
  <img width="630" height="72" alt="Screenshot_6" src="https://github.com/user-attachments/assets/469f9b05-bb70-4380-afda-664af4b2d68d" />


  * DELETE
  ```
    curl -X DELETE http://localhost:8080/api/cars/1
  ```
  <img width="370" height="56" alt="Screenshot_7" src="https://github.com/user-attachments/assets/1495e81f-3697-4241-b523-e1eed8157da2" />

4. Директория проекта на данный момент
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
├── Events/
│   ├── CarEvent.cs
│   ├── IEventPublisher.cs
│   └── RabbitMqEventPublisher.cs
├── json/
│   ├── cars.json
│   └── dillers.json
├── Models/
│   ├── Car.cs
│   └── Dealer.cs
├── Properties/
│   ├── launchSettings.json
├── Repositories/
│   ├── CarRepository.cs
│   ├── DealerRepository.cs
│   ├── EventPublishingCarRepository.cs
│   ├── ICarRepository.cs
│   └── IDealerRepository.cs
├── appsettings.json
│   └── appsettings.Development.json
├── CarDealershipApi.csproj
├── CarDealershipApi.http
├── db_relations.py
├── db_setup.py
├── docker-compose.yml
├── Dockerfile
├── main.py
└── Program.cs
```


## Lab 6 Разработка Web UI. JabaScript
1. Создайте страницу и подключите к ней код на JavaScript.
2. Реализуйте получение всех автомобилей и вывод каждого отдельным блоком.
3. Реализуйте поиск автомобиля по идентификатору с отображением результата.
4. Обработайте случай, когда автомобиль с указанным идентификатором не найден.
5. Добавьте в блок каждого автомобиля кнопку изменения, отправляющую запрос
методом PUT.
6. Добавьте кнопку удаления, отправляющую запрос методом DELETE, и обновляйте список после удаления.
7. Настройте доступ страницы к API одним из двух описанных способов и укажите в отчёте, каким именно.
8. Оформите отчёт по требованиям из общей части методических указаний.

## Решение лабораторной работы 



## Рабочие заметки 
Swagger
В коде конечная точка /weatherforecast не требует авторизации, но точки подключения Swagger требуют.

Следующий Curl передает маркер для проверки конечной JWT точки пользовательского интерфейса Swagger:
```
curl -i -H "Authorization: Bearer {TOKEN}" https://localhost:{PORT}/swagger/v1/swagger.json
```
