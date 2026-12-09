import sqlite3
import json
import os
from pathlib import Path


BASE_DIR = Path(__file__).resolve().parent
DB_FOLDER = BASE_DIR / 'data'
DB_PATH = DB_FOLDER / 'car_dealership.db'
JSON_FOLDER = BASE_DIR / 'json'
CARS_JSON = JSON_FOLDER / 'cars.json'
DEALERS_JSON = JSON_FOLDER / 'dilers.json'


# Создает папку под БД, если ее нет
def ensure_db_folder():
    DB_FOLDER.mkdir(parents=True, exist_ok=True)

# Проверкка на наличие папки и JSON-файлов
def check_json_folder():
    if not JSON_FOLDER.is_dir():
        raise FileNotFoundError(
            f"Папка с JSON-файлами не найдена: {JSON_FOLDER}"
        )
    for file in (CARS_JSON, DEALERS_JSON):
        if not file.is_file():
            raise FileNotFoundError(f"Файл не найден: {file}")

# Проверка на существование созданного файла БД
def database_exists():
    return DB_PATH.is_file()

# Возвращает соединение с БД с включенными внешними ключами
def get_connection():
    conn = sqlite3.connect(DB_PATH)
    conn.execute('PRAGMA foreign_keys = ON')
    return conn


# Создание структуры БД
def create_database():

    # Создаёт таблицы dealers и cars со связью 1:N.
    # Cначала dealers (родитель), потом cars (дочерняя)

    ensure_db_folder()
    conn = get_connection()
    cursor = conn.cursor()

    # Родительская таблица
    cursor.execute('''
    CREATE TABLE IF NOT EXISTS dealers (
        id INTEGER PRIMARY KEY AUTOINCREMENT,
        name TEXT NOT NULL,
        city TEXT NOT NULL,
        address TEXT NOT NULL,
        area TEXT,
        rating REAL
    )
    ''')

    # Дочерняя таблица с внешним ключом
    cursor.execute('''
    CREATE TABLE IF NOT EXISTS cars (
        id INTEGER PRIMARY KEY AUTOINCREMENT,
        firm TEXT NOT NULL,
        model TEXT NOT NULL,
        year INTEGER NOT NULL,
        power INTEGER NOT NULL,
        color TEXT NOT NULL,
        price INTEGER NOT NULL,
        dealer_id INTEGER,
        FOREIGN KEY (dealer_id) REFERENCES dealers(id) ON DELETE SET NULL
    )
    ''')

    cursor.execute(
        'CREATE INDEX IF NOT EXISTS idx_cars_dealer_id ON cars(dealer_id)'
    )

    conn.commit()
    conn.close()
    print(f"БД создана: {DB_PATH}")


# Загрузка JSON
def load_cars_data():
    with open(CARS_JSON, 'r', encoding='utf-8') as f:
        return json.load(f).get('cars', [])


def load_dealers_data():
    with open(DEALERS_JSON, 'r', encoding='utf-8') as f:
        return json.load(f)


# Вставка дилеров 
def insert_dealers(dealers):

    # Вставляет дилеров и возвращает список их id
    # (нужен для дальнейшей привязки машин)

    conn = get_connection()
    cursor = conn.cursor()

    # Чистим таблицы: сначала дочернюю, потом родительскую
    cursor.execute('DELETE FROM cars')
    cursor.execute('DELETE FROM dealers')

    dealer_ids = []
    for d in dealers:
        cursor.execute('''
            INSERT INTO dealers (name, city, address, area, rating)
            VALUES (?, ?, ?, ?, ?)
        ''', (
            d.get('Name', ''),
            d.get('City', ''),
            d.get('Address', ''),
            d.get('Area', ''),
            d.get('Rating', None)
        ))
        dealer_ids.append(cursor.lastrowid)

    conn.commit()
    conn.close()
    print(f"Загружено {len(dealer_ids)} дилеров")
    return dealer_ids


# Вставка машин (пока без привязки) 
def insert_cars(cars):

    # Вставляет машины без dealer_id — привязка будет позже

    conn = get_connection()
    cursor = conn.cursor()

    for car in cars:
        cursor.execute('''
            INSERT INTO cars (firm, model, year, power, color, price)
            VALUES (?, ?, ?, ?, ?, ?)
        ''', (
            car.get('firm', ''),
            car.get('model', ''),
            car.get('year', 0),
            car.get('power', 0),
            car.get('color', ''),
            car.get('price', 0)
        ))

    conn.commit()
    conn.close()
    print(f"Загружено {len(cars)} автомобилей (без привязки)")


# Полный цикл: создает БД, загружает дилеров и машины
# Возвращает dealer_id, кол-во машин
def init_and_fill():
 
    create_database()

    dealers = load_dealers_data()
    cars = load_cars_data()

    dealer_ids = insert_dealers(dealers)
    insert_cars(cars)

    return dealer_ids, len(cars)