def create():
    pass

def delete():
    pass

def research():
    pass

def close():
    print("До свидания!")
    exit()

def show():
    pass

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