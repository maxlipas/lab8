//Вар 6 Средний уровень
Queue<double> q=new Queue<double>();
q.Enqueue(2.1);
q.Enqueue(2.1);
q.Enqueue(5.3);
foreach (var item in q) Console.Write(item+" ");
Console.WriteLine();
q.Dequeue();
q.Enqueue(4.9);
foreach (var item in q) Console.Write(item + " ");
Console.WriteLine();
double s = 0;
foreach (var item in q) s+=item;
Console.WriteLine(s);

