using static System.Math;
namespace WindowsFormsApp1.NeuroNet
{
    class Neuron
    {
        // поля
        private NeuronType type; // тип нейрона
        private double[] weights; // его веса
        private double[] inputs; // его входы
        private double output; // его выход
        private double derivative; // производная

    // константы для функции активации
    private double a = 0.01d;

        // свойства 
        public double[] Weights { get => weights; set => weights = value; }
        public double[] Inputs { get => inputs; set => inputs = value; }
        public double Output { get => output; }
        public double Derivative { get => derivative; }

        // конструктор
        public Neuron(double[] memoryWeights, NeuronType typeNeuron)
        {
            type = typeNeuron;
            weights = memoryWeights;
        }

        // метод активации нейрона (нелинейные преобразования входного сигнала)
        public void Activator(double[] i)
        {
            inputs = i; // передача вектора входного сигнала в массив входных данных

            double sum = weights[0]; // Начинаем с веса смещения (bias)

            for (int j = 0; j < inputs.Length; j++)
            {
                sum += inputs[j] * weights[j + 1];
            }

            switch (type)
            {
                case NeuronType.Hidden: // для нейронов скрытого слоя
                    output = LeakyReLU(sum);
                    derivative = LeakyReLU_Derivativator(sum);
                    break;
                case NeuronType.Output: // для нейронов выходного слоя
                    output = Exp(sum);
                    break;
            }
        }

        private double LeakyReLU(double x)
        {
            // Если x > 0, возвращаем x.
            // Иначе, возвращаем x, умноженный на небольшой коэффициент 'a'.
            return x > 0 ? x : a * x;
        }
        private double LeakyReLU_Derivativator(double x)
        {
            // Если x > 0, производная равна 1.
            // Иначе, производная равна коэффициенту 'a'.
            return x > 0 ? 1 : a;
        }
    }
}