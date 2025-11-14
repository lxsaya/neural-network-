namespace WindowsFormsApp1.NeuroNet
{
    enum MemoryMode // режим работы с памятью
    {
        GET, // считывание памяти
        SET, // сохранение памяти
        INIT // инициализация памяти
    }

    enum NeuronType
    {
        Hidden, // скрытый
        Output // выходной
    }

    enum NetworkMode // режимы работы сети
    {
        Train, // обучение
        Test, // проверка
        Demo // распознавание
    }
}
