
def sift_down(arr, i, n):
    while True:
        left = 2 * i + 1
        right = 2 * i + 2
        largest = i

        if left < n and arr[left] > arr[largest]:
            largest = left
        if right < n and arr[right] > arr[largest]:
            largest = right

        if largest == i:
            break
        arr[i], arr[largest] = arr[largest], arr[i]
        i = largest


def build_max_heap(arr):
    """Задание 1: превращает любой список в убывающую куч"""
    n = len(arr)
    for i in range(n // 2 - 1, -1, -1):
        sift_down(arr, i, n)
    return arr


def heap_sort(arr):
    """Задание 2: сортировка кучей (по возр"""
    n = len(arr)
    build_max_heap(arr)

    for end in range(n - 1, 0, -1):
        arr[0], arr[end] = arr[end], arr[0]
        sift_down(arr, 0, end)
    return arr

numbers = [5, 3, 17, 10, 84, 19, 6, 22, 9]

heap = build_max_heap(list(numbers))
print("Исходный список:", numbers)
print("Куча:", heap)

print("Отсортировано:", heap_sort(list(numbers)))
