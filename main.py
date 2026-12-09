import os
from db_setup import (
    DB_PATH,
    BASE_DIR,
    check_json_folder,
    database_exists,
    init_and_fill,
)
from db_relations import link_cars_to_dealers, show_report


def main():
    print(f"Рабочая папка: {BASE_DIR}\n")

    # Проверка на наличие JSON-файлов, есть ли данные
    try:
        check_json_folder()
    except FileNotFoundError as e:
        print(f"ERROR: {e}")
        return

    # Спрашиваем про пересоздание БД
    if database_exists():
        print(f"\nБД 'car_dealership' уже существует: {DB_PATH}")
        answer = input("Пересоздать? (y/n): ").strip().lower()
        if answer == 'y':
            answer_2 = input("Подтвердите пересоздание БД (y/n): ").strip().lower()
            if answer_2 == 'y':
                os.remove(DB_PATH)
                print("Старая БД 'car_dealership' удалена\n")
            else: 
                print("\nРабота завершена без изменений ---->")
                show_report()
                print("\nDone ---->")
                return 
        else:
            print("\nРабота завершена без изменений ---->")
            show_report()
            print("\nDone ---->")
            return

    # Cоздание БД и загрузка данных
    print("\nСоздание и заполнение БД ---->")
    dealer_ids, cars_count = init_and_fill()

    # Создание связи один-ко-многим (связывание машин с дилерами)
    print("\nСоздание связи один-ко-многим ---->")
    link_cars_to_dealers(dealer_ids, strategy='random')

    # Вывод информации (отчет)
    show_report()

    print("\nDone ---->")


if __name__ == "__main__":
    main()