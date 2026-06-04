#include <iostream>
#include <cstdlib>
#include <ctime>
#include <windows.h>

using namespace std;

// структура вузла однозв'язного списку
struct Node {
    int data;
    Node* next;
};

class LinkedList {
private:
    Node* head;
    Node* tail;

    // очищення пам'яті: O(N)
    void clear() {
        Node* current = head;

        while (current != nullptr) {
            Node* next = current->next;
            delete current;
            current = next;
        }

        head = nullptr;
        tail = nullptr;
    }

public:
    LinkedList() {
        head = nullptr;
        tail = nullptr;
    }

    // деструктор: O(N)
    ~LinkedList() {
        clear();
    }

    // створення списку (загальний час O(N), але додавання кожного елемента O(1) завдяки tail)
    void createList(int count, int min_val, int max_val) {
        if (count <= 0) {
            cout << u8"Помилка: кількість елементів повинна бути більше 0.\n";
            return;
        }

        if (min_val > max_val) {
            cout << u8"Помилка: мінімальне значення більше максимального.\n";
            return;
        }

        // очищення старого списку
        clear();

        for (int i = 0; i < count; i++) {
            int value = min_val + rand() % (max_val - min_val + 1);
            Node* newNode = new Node{ value, nullptr };

            if (head == nullptr) {
                head = tail = newNode;
            }
            else {
                tail->next = newNode;
                tail = newNode;
            }
        }

        cout << u8"Список створено успішно.\n";
    }

    // перегляд: O(N)
    void printList() {
        if (head == nullptr) {
            cout << u8"Список порожній.\n";
            return;
        }

        Node* temp = head;
        cout << u8"Список: ";

        while (temp != nullptr) {
            cout << temp->data << " ";
            temp = temp->next;
        }

        cout << endl;
    }

    // пошук: O(N) у найгіршому випадку
    void search(int key) {
        if (head == nullptr) {
            cout << u8"Список порожній.\n";
            return;
        }

        Node* temp = head;
        int index = 0;
        bool found = false;

        while (temp != nullptr) {
            if (temp->data == key) {
                cout << u8"Елемент " << key << u8" знайдено на позиції " << index << endl;
                found = true;
            }
            temp = temp->next;
            index++;
        }

        if (!found) {
            cout << u8"Елемент не знайдено.\n";
        }
    }

    // вставка: O(N) на пошук позиції, O(1) на саме перезв'язування
    void insertAt(int index, int value) {
        if (index < 0) {
            cout << u8"Некоректна позиція.\n";
            return;
        }

        Node* newNode = new Node{ value, nullptr };

        // вставка на початок
        if (index == 0) {
            newNode->next = head;
            head = newNode;

            if (tail == nullptr) {
                tail = newNode;
            }

            cout << u8"Елемент вставлено.\n";
            return;
        }

        Node* temp = head;

        for (int i = 0; temp != nullptr && i < index - 1; i++) {
            temp = temp->next;
        }

        if (temp == nullptr) {
            cout << u8"Позиція виходить за межі списку.\n";
            delete newNode;
            return;
        }

        newNode->next = temp->next;
        temp->next = newNode;

        if (newNode->next == nullptr) {
            tail = newNode;
        }

        cout << u8"Елемент вставлено.\n";
    }

    // видалення: O(N) на пошук, O(1) на видалення вузла
    void removeByValue(int value) {
        if (head == nullptr) {
            cout << u8"Список порожній.\n";
            return;
        }

        // видалення голови
        if (head->data == value) {
            Node* temp = head;
            head = head->next;

            if (head == nullptr) {
                tail = nullptr;
            }

            delete temp;
            cout << u8"Елемент видалено.\n";
            return;
        }

        Node* current = head;

        while (current->next != nullptr && current->next->data != value) {
            current = current->next;
        }

        if (current->next == nullptr) {
            cout << u8"Елемент не знайдено.\n";
            return;
        }

        Node* temp = current->next;
        current->next = temp->next;

        if (temp == tail) { 
            tail = current;
        }

        delete temp;
        cout << u8"Елемент видалено.\n";
    }
};

int main() {
    // utf-8 console I/O
    SetConsoleOutputCP(CP_UTF8);
    SetConsoleCP(CP_UTF8);

    srand(time(nullptr));
    LinkedList list;

    int count, min_val, max_val;
    cout << u8"=== Створення списку ===\n";
    cout << u8"Введіть кількість елементів: ";
    cin >> count;
    cout << u8"Введіть мінімальне та максимальне значення (через пробіл): ";
    cin >> min_val >> max_val;

    list.createList(count, min_val, max_val);
    list.printList();

    cout << u8"\n=== Пошук елемента ===\n";
    int search_key;
    cout << u8"Введіть значення для пошуку: ";
    cin >> search_key;
    list.search(search_key);

    cout << u8"\n=== Вставка елемента ===\n";
    int index, insert_val;
    cout << u8"Введіть позицію (нумерація з 0) та значення для вставки (через пробіл): ";
    cin >> index >> insert_val;
    list.insertAt(index, insert_val);
    list.printList();

    cout << u8"\n=== Видалення елемента ===\n";
    int remove_val;
    cout << u8"Введіть значення першого елемента для видалення: ";
    cin >> remove_val;
    list.removeByValue(remove_val);
    list.printList();

    return 0;
}