class PriorityQueue:
    def __init__(self):
        self.data = []

    def size(self):
        return len(self.data)

    def is_empty(self):
        return len(self.data) == 0

    def peek(self):
        if self.is_empty():
            return None
        return self.data[0][1]

    def insert(self, value, priority):
        self.data.append([priority, value])
        i = len(self.data) - 1
        while i > 0:
            parent = (i - 1) // 2
            if self.data[i][0] > self.data[parent][0]:
                self.data[i], self.data[parent] = self.data[parent], self.data[i]
                i = parent
            else:
                break

    def remove(self):
        if self.is_empty():
            return None

        first = self.data[0]
        last = self.data.pop()

        if len(self.data) > 0:
            self.data[0] = last
            i = 0
            while True:
                left = 2 * i + 1 
                right = 2 * i + 2
                largest = i

                if left < len(self.data) and self.data[left][0] > self.data[largest][0]:
                    largest = left
                if right < len(self.data) and self.data[right][0] > self.data[largest][0]:
                    largest = right

                if largest == i:  
                    break
                self.data[i], self.data[largest] = self.data[largest], self.data[i]
                i = largest

        return first[1]

queue = PriorityQueue()
queue.insert("почта", 2)
queue.insert("сдать работу", 10)
queue.insert("обед", 5)
queue.insert("сон", 1)
queue.insert("звонок", 7)

print("Первый в очереди:", queue.peek())
print("Достаём по очереди:")
while not queue.is_empty():
    print(" ", queue.remove())
