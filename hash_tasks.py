def words_only_in_first(text1, text2):
    words1 = text1.split()# разбиваем строки на слова
    words2 = text2.split()

    second = set(words2)
    result = []
    added = set()

    for word in words1:
        if word not in second and word not in added:# поиск в set - O(1)
            result.append(word)
            added.add(word)
    return result


def two_sum(nums, target):
    seen = {}

    for i in range(len(nums)):
        need = target - nums[i] # какое число нужно в пару к текущему
        if need in seen:# такое число уже встречалось?? O(1)
            return [seen[need], i]
        seen[nums[i]] = i # запоминаем текущее число и его номер


print(words_only_in_first("мама мыла раму и раму", "мама мыла окно"))
print(two_sum([2, 7, 11, 15], 9))
