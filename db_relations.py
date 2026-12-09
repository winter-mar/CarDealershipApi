import random
import sqlite3
from db_setup import get_connection, DB_PATH


# Привязка машин к дилерам
def link_cars_to_dealers(dealer_ids, strategy='random'):

    # param dealer_ids: список id дилеров
    # param strategy: 'random' | 'by_price' | 'round_robin'
    # return: количество обновлённых машин

    if not dealer_ids:
        print("Нет дилеров, привязка невозможна")
        return 0

    conn = get_connection()
    cursor = conn.cursor()

    # Получаем все машины без дилера
    cursor.execute('SELECT id, price FROM cars WHERE dealer_id IS NULL')
    cars = cursor.fetchall()

    if not cars:
        conn.close()
        print("Нет машин для привязки")
        return 0

    if strategy == 'random':
        assignments = _strategy_random(cars, dealer_ids)
    elif strategy == 'round_robin':
        assignments = _strategy_round_robin(cars, dealer_ids)
    else:
        raise ValueError(f"Неизвестная стратегия: {strategy}")

    # Обновляем записи
    for car_id, dealer_id in assignments:
        cursor.execute(
            'UPDATE cars SET dealer_id = ? WHERE id = ?',
            (dealer_id, car_id)
        )

    conn.commit()
    conn.close()
    print(f"Привязано {len(assignments)} машин (стратегия: {strategy})")
    return len(assignments)


# Стратегии распределения 

#Случайное распределение 
def _strategy_random(cars, dealer_ids):
    return [(car_id, random.choice(dealer_ids)) for car_id, _ in cars]

# По кругу, равномерно между всеми дилерами
def _strategy_round_robin(cars, dealer_ids):
    return [
        (car_id, dealer_ids[i % len(dealer_ids)])
        for i, (car_id, _) in enumerate(cars)
    ]

# Возвращает список машин указанного дилера
def get_cars_by_dealer(dealer_id):
    conn = get_connection()
    cursor = conn.cursor()
    cursor.execute('''
        SELECT firm, model, year, price
        FROM cars
        WHERE dealer_id = ?
        ORDER BY price DESC
    ''', (dealer_id,))
    result = cursor.fetchall()
    conn.close()
    return result

# Список дилеров кол-во их машин (включая диеров без машин)
def get_dealers_with_car_count():
    conn = get_connection()
    cursor = conn.cursor()
    cursor.execute('''
        SELECT d.id, d.name, d.city, COUNT(c.id) AS cars_count
        FROM dealers d
        LEFT JOIN cars c ON c.dealer_id = d.id
        GROUP BY d.id
        ORDER BY cars_count DESC
    ''')
    result = cursor.fetchall()
    conn.close()
    return result

# Дилеры у которых нет машин
def get_dealers_without_cars():
    conn = get_connection()
    cursor = conn.cursor()
    cursor.execute('''
        SELECT d.name, d.city
        FROM dealers d
        LEFT JOIN cars c ON c.dealer_id = d.id
        WHERE c.id IS NULL
    ''')
    result = cursor.fetchall()
    conn.close()
    return result


# Вывод всей инфы
def show_report():
    conn = get_connection()
    cursor = conn.cursor()

    print("\nОтчёт о связях ---->")

    cursor.execute('SELECT COUNT(*) FROM dealers')
    dealers_total = cursor.fetchone()[0]
    cursor.execute('SELECT COUNT(*) FROM cars')
    cars_total = cursor.fetchone()[0]

    print(f"Дилеров: {dealers_total}")
    print(f"Автомобилей: {cars_total}")

    # Топ 5 дилеров по количеству машин
    print("\nТоп-5 дилеров по количеству машин ---->")
    for _, name, city, count in get_dealers_with_car_count()[:5]:
        print(f"  {name} ({city}): {count} машин")

    # Дилеры без машин
    empty = get_dealers_without_cars()
    print(f"\nДилеров без машин: {len(empty)}")
    for name, city in empty[:5]:
        print(f"  {name} ({city})")

    conn.close()