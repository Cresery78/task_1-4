import heapq


def dijkstra(matrix, start, end):

    n = len(matrix)

    # список мінімальних відстаней
    distances = [float('inf')] * n
    distances[start] = 0

    # для відновлення маршруту
    previous_nodes = [None] * n

    # черга з пріоритетом
    priority_queue = [(0, start)]

    while priority_queue:

        # отримуємо вершину з найменшою відстанню
        current_distance, current_node = heapq.heappop(priority_queue)

        # якщо вже знайдено коротший шлях - пропускаємо
        if current_distance > distances[current_node]:
            continue

        # якщо досягли кінцевої вершини
        if current_node == end:
            break

        # перевірка всіх сусідів
        for neighbor in range(n):

            weight = matrix[current_node][neighbor]

            # 0 означає відсутність ребра
            if weight > 0:

                new_distance = current_distance + weight

                # якщо знайдено коротший шлях
                if new_distance < distances[neighbor]:

                    distances[neighbor] = new_distance
                    previous_nodes[neighbor] = current_node

                    heapq.heappush(
                        priority_queue,
                        (new_distance, neighbor)
                    )

    # якщо шлях не існує
    if distances[end] == float('inf'):
        return None, []

    # відновлення маршруту
    path = []
    current = end

    while current is not None:
        path.insert(0, current)
        current = previous_nodes[current]

    return distances[end], path


# матриця ваг графа (Варіант 8)
matrix_delta = [
    [0, 8, 0, 4, 0, 0, 0, 0, 0],
    [8, 0, 1, 1, 0, 0, 0, 0, 0],
    [0, 1, 0, 0, 9, 20, 0, 0, 0],
    [4, 1, 0, 0, 7, 0, 1, 0, 0],
    [0, 0, 9, 7, 0, 5, 10, 0, 0],
    [0, 0, 20, 0, 5, 0, 0, 1, 1],
    [0, 0, 0, 1, 10, 0, 0, 1, 0],
    [0, 0, 0, 0, 0, 1, 1, 0, 6],
    [0, 0, 0, 0, 0, 1, 0, 6, 0]
]

# v3 -> індекс 2
# v9 -> індекс 8
start_node = 2
end_node = 8

# виклик алгоритму
min_distance, path_indices = dijkstra(
    matrix_delta,
    start_node,
    end_node
)

# виведення результату
if min_distance is None:

    print("Шлях між вершинами не існує.")

else:

    # перетворення індексів у назви вершин
    path_names = [f"v{i + 1}" for i in path_indices]

    print("Результат роботи алгоритму Дейкстри")
    print("-" * 40)

    print(f"Початкова вершина: v{start_node + 1}")
    print(f"Кінцева вершина: v{end_node + 1}")

    print(f"\nМінімальна вага маршруту: {min_distance}")

    print("Найкоротший маршрут:")
    print(" -> ".join(path_names))