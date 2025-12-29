

int[] array = { 12, 2, 13, 24, 5, 0, 7, 8, 4, 1 };
Console.Write("Сортировка: ");

bool end = true;
int shift = 1;
for (int i = 0; i < array.Length; i++) {
    for (int j = 0; j < array.Length - shift; j++) {
        if (array[j] > array[j + 1])
        {
            end = false;
            int temp = array[j + 1];
            array[j + 1] = array[j];
            array[j] = temp;
        }
    }
    if (end) {
        break;
    }
}

for (int i = 0; i < array.Length; i++) { 
    Console.Write(array[i] + " ");
}

Console.WriteLine("Новые данные 1");