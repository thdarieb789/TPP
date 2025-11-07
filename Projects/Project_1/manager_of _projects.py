file = "ttt.txt"



def create():
    print("Напиши заметку:")
    note = input().strip()
    with open(file, "a", encoding="utf-8") as f:
        f.write(note + "\n")
    print("Сохранено")

def delete():
    notes = show()
    if not notes:
        print("Нет заметок для удаления.")
        return
    print("Все заметки:")
    for i, note in enumerate(notes, 1):
        print(f"{i}. {note.strip()}")

        index = int(input("Введи номер заметки для удаления: ")) - 1
        if 0 <= index < len(notes):
            deleted = notes.pop(index)
            with open(file, "w", encoding="utf-8") as f:
                f.writelines(note + "\n" for note in notes if note.strip())
            print(f"Удалена заметка: {deleted.strip()}")
        else:
            print("Неверный номер.")


def research():
    query = input("Введи текст для поиска: ").strip().lower()
    if not query:
        print("Пустой запрос.")
        return

    notes = show()
    found = [note for note in notes if query in note.lower()]
    if found:
        print("Найденные заметки:")
        for note in found:
            print("- " + note.strip())
    else:
        print("Ничего не найдено.")


def close():
    print("До свидания!")
    exit()

def show():
    try:
        with open(file, "r", encoding="utf-8") as f:
            notes = [line for line in f if line.strip()]
    except FileNotFoundError:
        notes = []

    if notes:
        print("Все заметки:")
        for i, note in enumerate(notes, 1):
            print(f"{i}. {note.strip()}")
    else:
        print("Заметок пока нет.")

def interface():
    print("Здравствуй, пользователь! Это менеджер твоих заметок")
    while True:
        print('''Вот список допустимых команд:
        1. create - создать заметку
        2. delete - удалить заметку
        3. research - поиск заметки
        4. close - закрытие заметки
        5. show - открытие заметки.
        Введите номер выбранной команды (число от 1 до 5)''')
        answer = input()
        if answer == "1":
            create()
        elif answer == "2":
            delete()
        elif answer == "3":
            research()
        elif answer == "4":
            close()
        elif answer == "5":
            show()
        else:
            print('Введите что-нибудь из предложенных вариантов, пожалуйста')
            continue


interface()
file = open('ttt.txt', "rt")