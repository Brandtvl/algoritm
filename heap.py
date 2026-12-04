class MaxHeap:

    def __init__(self):
        self.data = []

    def size(self):
        return len(self.data)

    def peek(self):
        if len(self.data) == 0:
            return None
        return self.data[0]

    def insert(self, value):
        self.data.append(value)
        i = len(self.data) - 1
        while i > 0:
            parent = (i - 1) // 2
            if self.data[i] > self.data[parent]:
                self.data[i], self.data[parent] = self.data[parent], self.data[i]
                i = parent
            else:
                break

    def remove_max(self):
        """Достать и удалить самое большое число."""
        if len(self.data) == 0:
            return None

        biggest = self.data[0]
        last = self.data.pop()

        if len(self.data) > 0:
            self.data[0] = last
            i = 0
            while True:
                left = 2 * i + 1
                right = 2 * i + 2
                largest = i

                if left < len(self.data) and self.data[left] > self.data[largest]:
                    largest = left
                if right < len(self.data) and self.data[right] > self.data[largest]:
                    largest = right

                if largest == i:
                    break
                self.data[i], self.data[largest] = self.data[largest], self.data[i]
                i = largest

        return biggest

heap = MaxHeap()
for number in [5, 3, 17, 10, 84, 19, 6, 22, 9]:
    heap.insert(number)

print("Куча (список):", heap.data)
print("Самое большое:", heap.peek())

print("Достаём по очереди:")
result = []
while heap.size() > 0:
    result.append(heap.remove_max())
print(result)
