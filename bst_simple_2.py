class BSTNode:
    def __init__(self, val=0, left=None, right=None):
        self.val = val
        self.left = left
        self.right = right


class BinarySearchTree:
    def __init__(self):
        self.root = None

    def insert_recursive(self, node, val):
        if val < node.val:
            if node.left is None:
                node.left = BSTNode(val)
            else:
                self.insert_recursive(node.left, val)
        elif val > node.val:
            if node.right is None:
                node.right = BSTNode(val)
            else:
                self.insert_recursive(node.right, val)

    def insert(self, val):
        if self.root is None:
            self.root = BSTNode(val)
        else:
            self.insert_recursive(self.root, val)

    def search_recursive(self, node, val):
        if node is None:
            return False
        if node.val == val:
            return node
        elif val < node.val:
            return self.search_recursive(node.left, val)
        else:
            return self.search_recursive(node.right, val)

    def search(self, val):
        return self.search_recursive(self.root, val)


def build_balanced(tree, arr):
    if len(arr) == 0:
        return

    mid = len(arr) // 2
    tree.insert(arr[mid])

    left = arr[:mid]
    right = arr[mid + 1:]

    build_balanced(tree, left)
    build_balanced(tree, right)

def print_tree(node, level=0):
    if node is None:
        return
    print_tree(node.right, level + 1)
    print("      " * level + str(node.val))
    print_tree(node.left, level + 1)


array = [17, 6, 5, 20, 19, 18, 11, 14, 12, 13, 2, 4, 10]
bst = BinarySearchTree()
build_balanced(bst, sorted(set(array)))

print("Дерево (корень слева, правая ветка сверху):")
print_tree(bst.root)
print()
print("Корень:", bst.root.val)
print("Слева:", bst.root.left.val, "| справа:", bst.root.right.val)
print("Поиск 13:", bool(bst.search(13)))
print("Поиск 100:", bool(bst.search(100)))
