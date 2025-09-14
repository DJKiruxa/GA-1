using System;

class Program
{
    static int[,] graph;
    static double density;
    static int n;

    static List<List<int>> GeneratedSequences;
    static List<List<int>> Offspring;
    static List<List<int>> Generation;
    static int populationSize = 10;
    static int GenerationNumber = 10;
    static double mutationProbability = 1 ;

    static void Main()
    {
        while (true)
        {
            Console.Write("Введите количество вершин графа: ");
            if (!int.TryParse(Console.ReadLine(), out n) || n <= 0)
            {
                Console.WriteLine("Некорректное значение. Используется значение по умолчанию: 5.");
                n = 5;
            }

            Console.Write("Использовать случайную плотность? (y/n): ");
            if (Console.ReadLine()?.ToLower() == "y")
            {
                GenerateRandomDensity();
            }
            else
            {
                Console.Write("Введите плотность графа (0.0 - 1.0): ");
                if (!double.TryParse(Console.ReadLine(), out density) || density < 0 || density > 1)
                {
                    Console.WriteLine("Некорректная плотность. Используется значение по умолчанию: 0.4.");
                    density = 0.4;
                }
            }

            // Генерируем разреженный граф
            graph = GenerateSparseWeightedGraph(n, density);

            // Выводим матрицу смежности
            Console.WriteLine("\n=== Матрица смежности ===");
            PrintAdjacencyMatrix(graph, n);

            // Выводим список рёбер
            Console.WriteLine("\n=== Список рёбер (источник -> цель : вес) ===");
            PrintEdgeList(graph, n);

            // Информация о количестве рёбер
            int edgeCount = CountEdges(graph, n);
            int maxPossibleEdges = n * (n - 1) / 2;
            Console.WriteLine($"\n Статистика:");
            Console.WriteLine($"   Вершин: {n}");
            Console.WriteLine($"   Рёбер: {edgeCount} из {maxPossibleEdges} возможных ({density:P1})");



            GeneratedSequences = GenerateVertexSequences(graph);

            Generation = GeneratedSequences;
            Console.WriteLine("\n---");
            for (int i = 0; i < GenerationNumber; i++)
            {
                Console.WriteLine("Поколение " + i);
                Offspring = CrossoverPopulation(Generation, graph);

                Generation = CreateNewGeneration(Generation, Offspring, graph, populationSize);
            }
            Console.Write("Сгенерировать новый граф? (y/n): ");
            if (Console.ReadLine()?.ToLower() == "n")
            {
                break;
            }

            Console.WriteLine();
        }
        Console.WriteLine("\nНажмите любую клавишу для выхода...");
        Console.ReadKey();
    }




    #region Генерация и вывод графа

    /// <summary>
    /// Генерирует случайную плотность графа в диапазоне [0.1, 0.8]
    /// Можно изменить границы при необходимости
    /// </summary>
    static void GenerateRandomDensity(double min = 0.6, double max = 1.0)
    {
        if (min < 0) min = 0;
        if (max > 1) max = 1;
        if (min > max) min = max;

        Random rand = new Random();
        density = Math.Round(rand.NextDouble() * (max - min) + min, 2);
    }
    /// <summary>
    /// Генерирует случайный неориентированный взвешенный разреженный граф.
    /// </summary>
    /// <param name="n">Количество вершин</param>
    /// <param name="density">Плотность графа (0.0 - 1.0)</param>
    static int[,] GenerateSparseWeightedGraph(int n, double density)
    {
        Random rand = new Random();
        int[,] graph = new int[n, n]; // Инициализировано нулями

        // Общее количество возможных рёбер в неориентированном графе без петель
        int maxPossibleEdges = n * (n - 1) / 2;
        int targetEdges = (int)(maxPossibleEdges * density);

        // Создаём список всех возможных рёбер (i, j), где i < j
        var possibleEdges = new List<(int i, int j)>();
        for (int i = 0; i < n; i++)
        {
            for (int j = i + 1; j < n; j++)
            {
                possibleEdges.Add((i, j));
            }
        }

        // Перемешиваем список возможных рёбер
        for (int i = 0; i < possibleEdges.Count; i++)
        {
            int swapIndex = rand.Next(possibleEdges.Count);
            (possibleEdges[i], possibleEdges[swapIndex]) = (possibleEdges[swapIndex], possibleEdges[i]);
        }

        // Выбираем первые targetEdges рёбер
        int edgesAdded = 0;
        foreach (var (i, j) in possibleEdges)
        {
            if (edgesAdded >= targetEdges) break;

            int weight = rand.Next(1, 101); // Вес от 1 до 100
            graph[i, j] = weight;
            graph[j, i] = weight; // Неориентированный граф
            edgesAdded++;
        }

        return graph;
    }

    /// <summary>
    /// Выводит матрицу смежности графа.
    /// </summary>
    static void PrintAdjacencyMatrix(int[,] graph, int n)
    {
        // Заголовки столбцов
        Console.Write("     ");
        for (int j = 0; j < n; j++)
        {
            Console.Write($"{j,4}");
        }
        Console.WriteLine();

        // Разделитель
        Console.Write("    ");
        for (int j = 0; j < n; j++)
        {
            Console.Write("----");
        }
        Console.WriteLine();

        // Строки матрицы
        for (int i = 0; i < n; i++)
        {
            Console.Write($"{i} | ");
            for (int j = 0; j < n; j++)
            {
                if (graph[i, j] == 0)
                    Console.Write("   -"); // Нет ребра
                else
                    Console.Write($"{graph[i, j],3}");
            }
            Console.WriteLine();
        }
    }

    /// <summary>
    /// Выводит список рёбер графа (без дубликатов).
    /// </summary>
    static void PrintEdgeList(int[,] graph, int n)
    {
        bool hasEdges = false;
        for (int i = 0; i < n; i++)
        {
            for (int j = i + 1; j < n; j++)
            {
                if (graph[i, j] != 0)
                {
                    Console.WriteLine($"  {i} -> {j} : {graph[i, j]}");
                    hasEdges = true;
                }
            }
        }

        if (!hasEdges)
        {
            Console.WriteLine("  (нет рёбер)");
        }
    }

    /// <summary>
    /// Подсчитывает количество рёбер в графе.
    /// </summary>
    static int CountEdges(int[,] graph, int n)
    {
        int count = 0;
        for (int i = 0; i < n; i++)
        {
            for (int j = i + 1; j < n; j++)
            {
                if (graph[i, j] != 0)
                    count++;
            }
        }
        return count;
    }



    #endregion


    #region Генерация родительского поколения
    static List<List<int>> GenerateVertexSequences(int[,] graph)
    {
        Random rand = new Random();
        List<List<int>> validSequences = new List<List<int>>();
        List<string> failedAttempts = new List<string>();
        List<List<int>> allGeneratedPaths = new List<List<int>>(); // Для подсчёта невалидных
        HashSet<string> seenPaths = new HashSet<string>(); // Для уникальности

        int n = graph.GetLength(0);
        if (n <= 0)
        {
            Console.WriteLine("❌ Ошибка: граф пуст или повреждён.");
            return null;
        }

        int minSeqLength = Math.Min(n, Math.Max(3, n - 2));
        int maxSeqLength = n;

        Console.WriteLine($"\n=== Генерация последовательностей вершин ===");
        Console.WriteLine($"Количество вершин в графе: {n}");
        Console.WriteLine($"Минимальная длина последовательности: {minSeqLength}");
        Console.WriteLine($"Максимальная длина: {maxSeqLength}");

        // --- ШАГ 1: Выбор режима длины ---
        int fixedLength;
        Console.WriteLine("\nВыберите способ задания длины последовательности:");
        Console.WriteLine("1. Ручной ввод длины");
        Console.WriteLine("2. Автоматическая генерация (случайная длина в диапазоне)");

        while (true)
        {
            Console.Write("Введите выбор (1 или 2): ");
            if (int.TryParse(Console.ReadLine(), out int choice) && (choice == 1 || choice == 2))
            {
                if (choice == 1)
                {
                    Console.Write($"Введите длину последовательности ({minSeqLength}–{maxSeqLength}): ");
                    if (int.TryParse(Console.ReadLine(), out int input) && input >= minSeqLength && input <= maxSeqLength)
                    {
                        fixedLength = input;
                        Console.WriteLine($"→ Установлена фиксированная длина: {fixedLength}");
                    }
                    else
                    {
                        fixedLength = minSeqLength;
                        Console.WriteLine($"→ Некорректный ввод. Установлена минимальная длина: {fixedLength}");
                    }
                }
                else
                {
                    fixedLength = rand.Next(minSeqLength, maxSeqLength + 1);
                    Console.WriteLine($"→ Случайно сгенерирована длина: {fixedLength}");
                }
                break;
            }
            Console.WriteLine("Некорректный ввод. Введите 1 или 2.");
        }

        // --- ШАГ 2: Фиксируем первую и последнюю вершину ---
        int startVertex, endVertex;
        if (n == 1)
        {
            startVertex = endVertex = 0;
        }
        else
        {
            do
            {
                startVertex = rand.Next(n);
                endVertex = rand.Next(n);
            } while (startVertex == endVertex);
        }

        Console.WriteLine($"\n🔹 Фиксированные точки для всех последовательностей:");
        Console.WriteLine($"   Начало: {startVertex}, Конец: {endVertex}");

        // --- ШАГ 3: Количество последовательностей ---
        int sequenceCount;
        Console.WriteLine("\nВыберите способ задания количества последовательностей:");
        Console.WriteLine("1. Ручной ввод (чётное ≥2)");
        Console.WriteLine("2. Случайная генерация");

        while (true)
        {
            Console.Write("Введите выбор (1 или 2): ");
            if (int.TryParse(Console.ReadLine(), out int choice) && (choice == 1 || choice == 2))
            {
                if (choice == 1)
                {
                    Console.Write("Введите количество последовательностей (чётное, ≥2): ");
                    if (int.TryParse(Console.ReadLine(), out int input))
                    {
                        if (input <= 1)
                        {
                            sequenceCount = 2;
                            Console.WriteLine($"→ Установлено: 2");
                        }
                        else
                        {
                            sequenceCount = input - 1;
                            Console.WriteLine($"→ Отняли 1: {input} → {sequenceCount}");
                        }
                    }
                    else
                    {
                        sequenceCount = 2;
                        Console.WriteLine("→ Установлено: 2");
                    }
                }
                else
                {
                    int maxPossible = Math.Min(20, n * n);
                    sequenceCount = rand.Next(maxPossible / 2) * 2 + 2;
                    if (sequenceCount < 2) sequenceCount = 2;
                    Console.WriteLine($"→ Случайно сгенерировано: {sequenceCount}");
                }
                break;
            }
            Console.WriteLine("Некорректный ввод. Введите 1 или 2.");
        }

        if (sequenceCount < 2) sequenceCount = 2;
        if (sequenceCount % 2 != 0) sequenceCount++;

        Console.WriteLine($" Итоговое количество требуемых последовательностей: {sequenceCount}");

        // --- ПРОВЕРКА: Максимально возможное количество уникальных путей ---
        var allVertices = new List<int>();
        for (int i = 0; i < n; i++) allVertices.Add(i);

        var internalVertices = new List<int>(allVertices);
        internalVertices.Remove(startVertex);
        if (startVertex != endVertex) internalVertices.Remove(endVertex);

        int maxPossibleUniquePaths = 0;
        int internalLength = fixedLength - 2;
        if (internalLength >= 0)
        {
            if (internalLength == 0)
            {
                maxPossibleUniquePaths = 1;
            }
            else if (internalVertices.Count >= internalLength)
            {
                maxPossibleUniquePaths = internalLength <= 0 ? 1 : (int)Math.Min((long)int.MaxValue, Factorial(internalVertices.Count) / Factorial(internalVertices.Count - internalLength));
            }
            else
            {
                maxPossibleUniquePaths = 1;
            }
        }

        int safetyLimit = Math.Max(sequenceCount * 5, 100);
        int attempts = 0;
        int successful = 0;

        Console.WriteLine($"\n Теоретически возможно уникальных путей: {maxPossibleUniquePaths}");
        Console.WriteLine($" Установлен лимит попыток: {safetyLimit} (защита от зацикливания)");

        Console.WriteLine($"\n--- Генерация уникальных валидных путей (ожидается {sequenceCount}) ---");

        while (successful < sequenceCount && attempts < safetyLimit)
        {
            attempts++;
            List<int> path = new List<int> { startVertex };
            HashSet<int> visited = new HashSet<int> { startVertex };
            bool success = false;

            int current = startVertex;
            const int maxAttemptsPerPath = 30;
            int pathAttempts = 0;

            while (path.Count < fixedLength && pathAttempts < maxAttemptsPerPath)
            {
                pathAttempts++;

                if (path.Count == fixedLength - 1)
                {
                    if (graph[current, endVertex] > 0 && !visited.Contains(endVertex))
                    {
                        path.Add(endVertex);
                        visited.Add(endVertex);
                        success = true;
                        break;
                    }
                    else
                    {
                        break;
                    }
                }

                var neighbors = new List<int>();
                for (int next = 0; next < n; next++)
                {
                    if (graph[current, next] > 0 && !visited.Contains(next))
                    {
                        neighbors.Add(next);
                    }
                }

                if (neighbors.Count == 0) break;

                int nextVertex = neighbors[rand.Next(neighbors.Count)];
                path.Add(nextVertex);
                visited.Add(nextVertex);
                current = nextVertex;
            }

            // Сохраняем путь в общий список для анализа
            allGeneratedPaths.Add(new List<int>(path));

            // Проверка на корректность структуры и весов
            if (path.Count == fixedLength && path[0] == startVertex && path[^1] == endVertex)
            {
                int totalWeight = 0;
                bool isValid = true;
                for (int i = 0; i < path.Count - 1; i++)
                {
                    int u = path[i], v = path[i + 1];
                    if (graph[u, v] == 0)
                    {
                        isValid = false;
                        break;
                    }
                    totalWeight += graph[u, v];
                }

                if (isValid)
                {
                    string pathKey = string.Join(" → ", path);

                    //  ПРОВЕРКА ДУБЛИКАТОВ — БЕЗОПАСНАЯ
                    if (seenPaths.Contains(pathKey))
                    {
                        failedAttempts.Add($"[{attempts}] Дубликат: {pathKey}");
                        continue; // Пропускаем дубль
                    }

                    validSequences.Add(new List<int>(path));
                    seenPaths.Add(pathKey);
                    successful++;

                    Console.WriteLine($" [{successful}/{sequenceCount}] {pathKey} (вес: {totalWeight})");
                    continue;
                }
            }

            // Неудачная попытка — сохраняем как неудачу
            string failDesc = $"[{attempts}] {startVertex} → ... → {endVertex} (длина: {path.Count}, ожидалось: {fixedLength}) — невалидный путь";
            failedAttempts.Add(failDesc);
        }

        // --- ПРОВЕРКА: Почему остановились? ---
        if (successful < sequenceCount)
        {
            if (attempts >= safetyLimit)
            {
                Console.WriteLine($"\n **Превышен лимит попыток ({safetyLimit}) — остановлено**");
                Console.WriteLine($"   Требовалось: {sequenceCount}, получено: {successful}");
            }
            else if (maxPossibleUniquePaths > 0 && successful >= maxPossibleUniquePaths)
            {
                Console.WriteLine($"\n**Исчерпаны все возможные уникальные пути ({maxPossibleUniquePaths})**");
                Console.WriteLine($"   Требовалось: {sequenceCount}, получено: {successful}");
            }
            else
            {
                Console.WriteLine($"\n **Не удалось найти достаточно валидных путей**");
                Console.WriteLine($"   Требовалось: {sequenceCount}, получено: {successful}");
            }
        }
        else
        {
            Console.WriteLine($"\n Успешно сгенерировано {successful} уникальных путей");
        }

        // --- ВЫВОД: УДАЛЁННЫЕ НЕВАЛИДНЫЕ ПУТИ ---
        int invalidCount = 0;
        foreach (var path in allGeneratedPaths)
        {
            bool isValid = true;
            for (int i = 0; i < path.Count - 1; i++)
            {
                if (graph[path[i], path[i + 1]] == 0)
                {
                    invalidCount++;
                    break;
                }
            }
        }

        // Убираем дубликаты из невалидных — но просто считаем их
        Console.WriteLine($"\n  **Удалено невалидных путей (с нулевыми рёбрами): {invalidCount}**");

        // --- ВЫВОД: УДАЛЁННЫЕ ДУБЛИКАТЫ ---
        int duplicateCount = failedAttempts.Count(x => x.StartsWith("[") && x.Contains("Дубликат"));
        if (duplicateCount > 0)
        {
            Console.WriteLine($" **Удалено дубликатов: {duplicateCount}**");
        }

        // --- ВЫВОД СТАТИСТИКИ ПО НЕУДАЧАМ (остальные) ---
        if (failedAttempts.Count > 0)
        {
            Console.WriteLine($"\n  **Неудачные попытки (всего: {failedAttempts.Count})**");
            int showCount = Math.Min(5, failedAttempts.Count);
            for (int i = 0; i < showCount; i++)
            {
                if (!failedAttempts[i].Contains("Дубликат")) // Не показываем дубликаты отдельно — они уже учтены
                    Console.WriteLine($"   {failedAttempts[i]}");
            }
            int otherFailures = failedAttempts.Count - duplicateCount;
            if (otherFailures > 5)
            {
                Console.WriteLine($"   ... и ещё {otherFailures - 5} неудач");
            }
        }

        Console.WriteLine($"\n Итого: {successful} уникальных валидных последовательностей из {attempts} попыток.");

        return validSequences;
    }



    // Вспомогательный метод: факториал (для подсчёта перестановок)
    static long Factorial(int n)
    {
        if (n <= 1) return 1;
        long result = 1;
        for (int i = 2; i <= n; i++)
            result *= i;
        return result;
    }
    #endregion

    #region Методы скрещивания
    /// <summary>
    /// Одноточечное скрещивание: выбирается одна точка l_k ∈ [1, L-2]
    /// Потомок 1: [parent1[0..l_k] + parent2[l_k+1..end-1]]
    /// Потомок 2: [parent2[0..l_k] + parent1[l_k+1..end-1]]
    /// </summary>
    static List<List<int>> SinglePointCrossover(List<int> parent1, List<int> parent2)
    {
        if (parent1 == null || parent2 == null || parent1.Count < 3 || parent2.Count != parent1.Count)
            throw new ArgumentException("Последовательности должны быть ненулевыми, длиной ≥3 и одинаковой длины.");

        int n = parent1.Count;
        int length = n - 2; // длина внутренней части (без start и end)

        Random rand = new Random();

        // Выбираем точку скрещивания в диапазоне [1, length-1] → чтобы были обе части
        int crossoverPoint = rand.Next(1, length); // [1, length-1] включительно

        List<int> child1 = new List<int>(parent1);
        List<int> child2 = new List<int>(parent2);

        // Меняем только внутренние элементы (индексы 1 до n-2)
        for (int i = crossoverPoint; i < length; i++)
        {
            child1[i + 1] = parent2[i + 1]; // i+1 потому что parent[0] = start, parent[1] = первый внутренний
            child2[i + 1] = parent1[i + 1];
        }
        child1 = MutateSequence(child1, graph, mutationProbability);
        child2 = MutateSequence(child1, graph, mutationProbability);
        return new List<List<int>> { child1, child2 };
    }

    /// <summary>
    /// Двуточечное скрещивание: две случайные точки l1, l2 ∈ [1, L-2], l1 ≠ l2
    /// Потомок 1: [parent1[0..l1] + parent2[l1+1..l2] + parent1[l2+1..end-1]]
    /// Потомок 2: [parent2[0..l1] + parent1[l1+1..l2] + parent2[l2+1..end-1]]
    /// </summary>
    static List<List<int>> TwoPointCrossover(List<int> parent1, List<int> parent2)
    {
        if (parent1 == null || parent2 == null || parent1.Count < 4 || parent2.Count != parent1.Count)
            throw new ArgumentException("Последовательности должны быть ненулевыми, длиной ≥4 и одинаковой длины.");

        int n = parent1.Count;
        int length = n - 2; // длина внутренней части

        Random rand = new Random();

        // Выбираем две разные точки в [1, length-1]
        int point1 = rand.Next(1, length);
        int point2 = rand.Next(1, length);
        while (point1 == point2) // гарантируем разницу
        {
            point2 = rand.Next(1, length);
        }

        // Упорядочиваем точки: point1 ≤ point2
        if (point1 > point2)
        {
            (point1, point2) = (point2, point1);
        }

        List<int> child1 = new List<int>(parent1);
        List<int> child2 = new List<int>(parent2);

        // Меняем внутреннюю часть между двумя точками
        for (int i = point1; i < point2; i++)
        {
            child1[i + 1] = parent2[i + 1];
            child2[i + 1] = parent1[i + 1];
        }
        child1 = MutateSequence(child1, graph, mutationProbability);
        child2 = MutateSequence(child1, graph, mutationProbability);
        return new List<List<int>> { child1, child2 };
    }

    /// <summary>
    /// Однородное скрещивание: для каждой позиции внутри (индексы 1..L-2)
    /// равновероятно выбирается ген от родителя 1 или 2 (50/50)
    /// </summary>
    static List<List<int>> UniformCrossover(List<int> parent1, List<int> parent2)
    {
        if (parent1 == null || parent2 == null || parent1.Count < 3 || parent2.Count != parent1.Count)
            throw new ArgumentException("Последовательности должны быть ненулевыми, длиной ≥3 и одинаковой длины.");

        int n = parent1.Count;
        int length = n - 2; // длина внутренней части

        Random rand = new Random();

        List<int> child1 = new List<int>(parent1);
        List<int> child2 = new List<int>(parent2);

        // Для каждой внутренней позиции (индексы 1 до n-2)
        for (int i = 1; i <= n - 2; i++)
        {
            if (rand.NextDouble() < 0.5)
            {
                // Случайно выбираем ген от parent1 для child1, от parent2 для child2
                child1[i] = parent1[i];
                child2[i] = parent2[i];
            }
            else
            {
                // Иначе — наоборот
                child1[i] = parent2[i];
                child2[i] = parent1[i];
            }
        }
        child1 = MutateSequence(child1, graph, mutationProbability);
        child2 = MutateSequence(child1, graph, mutationProbability);
        return new List<List<int>> { child1, child2 };
    }


    static List<List<int>> CrossoverPopulation(List<List<int>> sequences, int[,] graph)
    {
        if (sequences == null || sequences.Count == 0)
            return new List<List<int>>();

        Random rand = new Random();
        List<List<int>> offspring = new List<List<int>>();

        // Создаём копию списка для случайного выбора (чтобы не менять оригинал)
        var available = new List<List<int>>(sequences);

        // Перемешиваем список для случайного выбора пар
        for (int i = 0; i < available.Count; i++)
        {
            int j = rand.Next(available.Count);
            (available[i], available[j]) = (available[j], available[i]);
        }

        Console.WriteLine("\n=== ГЕНЕТИЧЕСКОЕ СКРЕЩИВАНИЕ ===\n");

        // Обрабатываем пары
        for (int i = 0; i < available.Count - 1; i += 2)
        {
            var parent1 = available[i];
            var parent2 = available[i + 1];

            // Вычисляем вес родителей
            int weight1 = CalculatePathWeight(parent1, graph);
            int weight2 = CalculatePathWeight(parent2, graph);

            // Случайно выбираем один из трёх операторов
            int crossoverType = rand.Next(3); // 0, 1, или 2
            string operatorName = crossoverType switch
            {
                0 => "Одноточечное",
                1 => "Двуточечное",
                2 => "Однородное",
                _ => "Неизвестно"
            };

            List<List<int>> children;
            switch (crossoverType)
            {
                case 0:
                    children = SinglePointCrossover(parent1, parent2);
                    break;
                case 1:
                    children = TwoPointCrossover(parent1, parent2);
                    break;
                case 2:
                    children = UniformCrossover(parent1, parent2);
                    break;
                default:
                    throw new InvalidOperationException("Неверный тип скрещивания.");
            }

            // Вычисляем вес потомков
            int child1Weight = CalculatePathWeight(children[0], graph);
            int child2Weight = CalculatePathWeight(children[1], graph);

            // Выводим информацию о паре
            Console.WriteLine($" Пара {i / 2 + 1}:");
            Console.WriteLine($" Родитель 1: [{string.Join(" → ", parent1)}] → Вес: {weight1}");
            Console.WriteLine($" Родитель 2: [{string.Join(" → ", parent2)}] → Вес: {weight2}");
            Console.WriteLine($" Оператор: {operatorName}");
            Console.WriteLine($" Потомок 1:  [{string.Join(" → ", children[0])}] → Вес: {child1Weight}");
            Console.WriteLine($" Потомок 2:  [{string.Join(" → ", children[1])}] → Вес: {child2Weight}");
            Console.WriteLine();

            // Добавляем потомков в результат
            offspring.Add(children[0]);
            offspring.Add(children[1]);
        }

        // Если осталась одна последовательность без пары — добавляем её как есть
        if (available.Count % 2 == 1)
        {
            var solo = available[^1];
            int soloWeight = CalculatePathWeight(solo, graph);
            offspring.Add(new List<int>(solo));

            Console.WriteLine($" Нечётная последовательность (без пары):");
            Console.WriteLine($" Сохранена как есть: [{string.Join(" → ", solo)}] → Вес: {soloWeight}\n");
        }

        Console.WriteLine($" Всего создано потомков: {offspring.Count} (из {sequences.Count} родителей)");
        return offspring;
    }

    /// <summary>
    /// Вспомогательный метод: вычисляет суммарный вес пути по графу
    /// </summary>
    static int CalculatePathWeight(List<int> path, int[,] graph)
    {
        if (path == null || path.Count < 2) return 0;

        int total = 0;
        for (int i = 0; i < path.Count - 1; i++)
        {
            int u = path[i];
            int v = path[i + 1];
            if (graph[u, v] <= 0)
                return -1; // невалидный путь (можно пометить)
            total += graph[u, v];
        }
        return total;
    }
    #endregion

    #region Генерация нового поколения

    static List<List<int>> CreateNewGeneration(List<List<int>> parents, List<List<int>> offspring, int[,] graph, int _populationSize)
    {
        Console.WriteLine("\n=== ФОРМИРОВАНИЕ НОВОГО ПОКОЛЕНИЯ ===");

        // ШАГ 1: Объединяем родителей и потомков
        var allIndividuals = new List<List<int>>(parents);
        allIndividuals.AddRange(offspring);

        Console.WriteLine($"Объединено индивидуумов: {allIndividuals.Count} (родителей: {parents.Count}, потомков: {offspring.Count})");

        // ШАГ 2: Фильтруем только валидные пути (все рёбра имеют вес > 0)
        var validIndividuals = new List<(List<int> path, int weight)>();

        foreach (var path in allIndividuals)
        {
            int weight = CalculatePathWeight(path, graph);
            if (weight > 0) // Только валидные пути (вес > 0)
            {
                validIndividuals.Add((path, weight));
            }
        }

        int invalidCount = allIndividuals.Count - validIndividuals.Count;
        Console.WriteLine($"Удалено невалидных путей (с нулевыми рёбрами): {invalidCount}");
        Console.WriteLine($"Осталось валидных: {validIndividuals.Count}");

        // ШАГ 3: Сортируем по возрастанию веса (лучшие — с минимальным весом)
        var sortedByWeight = validIndividuals.OrderBy(x => x.weight).ToList();

        // ШАГ 4: Ограничиваем размер популяции
        var finalGeneration = new List<List<int>>();
        int takeCount = Math.Min(_populationSize, sortedByWeight.Count);
        for (int i = 0; i < takeCount; i++)
        {
            finalGeneration.Add(sortedByWeight[i].path);
        }

        // ШАГ 5: Выводим топ-10 лучших (если есть)
        Console.WriteLine($"\n Топ {takeCount} лучших путей (по весу):");
        for (int i = 0; i < Math.Min(10, finalGeneration.Count); i++)
        {
            var path = finalGeneration[i];
            var weight = sortedByWeight[i].weight;
            Console.WriteLine($"  {i + 1}. [{string.Join(" → ", path)}] → Вес: {weight}");
        }

        if (sortedByWeight.Count > _populationSize)
        {
            Console.WriteLine($"\n Отброшено {sortedByWeight.Count - _populationSize} худших индивидуумов.");
        }

        Console.WriteLine($"\n Итоговое поколение: {finalGeneration.Count} индивидуумов (максимум: {_populationSize})");

        return finalGeneration;
    }
    #endregion

    #region Мутация

    static List<int> MutateSequence(List<int> sequence, int[,] graph, double _mutationProbability)
    {
        if (sequence == null || sequence.Count < 3) return new List<int>(sequence); // Нельзя мутировать короткие

        Random rand = new Random();

        // С вероятностью mutationProbability применяем мутацию
        if (rand.NextDouble() >= _mutationProbability)
            return new List<int>(sequence); // Без изменений

        int n = graph.GetLength(0);
        int length = sequence.Count;
        var mutated = new List<int>(sequence); // Копия для модификации

        // Определяем диапазон для мутации: только внутренние вершины (не start и не end)
        int startIdx = 1;      // индекс первой внутренней
        int endIdx = length - 2; // индекс последней внутренней

        if (startIdx > endIdx) return mutated; // Нет внутренних — нельзя мутировать

        // --- ШАГ 1: Попытка заменить одну случайную внутреннюю вершину ---
        int mutateIndex = rand.Next(startIdx, endIdx + 1); // [startIdx, endIdx] включительно
        int oldVertex = mutated[mutateIndex];

        // Находим все возможные замены для позиции mutateIndex
        var candidates = new List<int>();
        int prev = mutated[mutateIndex - 1]; // предыдущая вершина
        int next = mutated[mutateIndex + 1]; // следующая вершина

        for (int candidate = 0; candidate < n; candidate++)
        {
            // Не менять на ту же вершину
            if (candidate == oldVertex) continue;

            // Должны быть рёбра: prev → candidate и candidate → next
            if (graph[prev, candidate] > 0 && graph[candidate, next] > 0)
            {
                candidates.Add(candidate);
            }
        }

        if (candidates.Count > 0)
        {
            int newVertex = candidates[rand.Next(candidates.Count)];
            mutated[mutateIndex] = newVertex;
            Console.WriteLine($" Мутация (одинарная): вершина {oldVertex} → {newVertex} на позиции {mutateIndex}");
            return mutated;
        }

        // --- ШАГ 2: Попытка заменить две подряд идущие внутренние вершины ---
        // Выбираем случайную пару из внутренних (с учётом границ)
        if (endIdx - startIdx >= 1) // хотя бы два элемента
        {
            int pairStart = rand.Next(startIdx, endIdx); // [startIdx, endIdx-1]
            int pairEnd = pairStart + 1;

            int prevBefore = mutated[pairStart - 1]; // перед парой
            int nextAfter = mutated[pairEnd + 1];    // после пары

            // Перебираем все возможные пары (v1, v2), где v1 ≠ old1, v2 ≠ old2
            var candidatePairs = new List<(int v1, int v2)>();

            for (int v1 = 0; v1 < n; v1++)
            {
                if (v1 == mutated[pairStart]) continue; // не менять на ту же

                // Проверим связь: prevBefore → v1
                if (graph[prevBefore, v1] == 0) continue;

                for (int v2 = 0; v2 < n; v2++)
                {
                    if (v2 == mutated[pairEnd]) continue; // не менять на ту же
                    if (v1 == v2) continue; // не допускаем одинаковые в паре (опционально)

                    // Проверим связи: v1 → v2 и v2 → nextAfter
                    if (graph[v1, v2] > 0 && graph[v2, nextAfter] > 0)
                    {
                        candidatePairs.Add((v1, v2));
                    }
                }
            }

            if (candidatePairs.Count > 0)
            {
                var chosen = candidatePairs[rand.Next(candidatePairs.Count)];
                mutated[pairStart] = chosen.v1;
                mutated[pairEnd] = chosen.v2;
                Console.WriteLine($" Мутация (двойная): [{mutated[pairStart]} → {mutated[pairEnd]}] на позициях [{pairStart}, {pairEnd}]");
                return mutated;
            }
        }

        // --- ШАГ 3: Ни одну, ни две замены сделать нельзя → оставляем без изменений ---
        Console.WriteLine(" Мутация невозможна: нет подходящих замен для одной или двух вершин");
        return mutated; // без изменений
    }
    #endregion


}