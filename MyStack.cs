using System;
using System.Collections;
using System.Collections.Generic;
using System.Numerics;
using Conteiners;

namespace Conteiner
{
    public class Stack<T> : IEnumerable<T> 
    {
        private MyVector<T> vector;
        public int Size { get { return vector.Size; } }
        public Stack()
        {
            vector = new MyVector<T>();
        }
        public IEnumerator<T> GetEnumerator()
        {
            for (int i = Size - 1; i >= 0; --i)
            {
                yield return vector[i];
            }
        }
        IEnumerator IEnumerable.GetEnumerator()
        {
            return GetEnumerator();
        }

        public void Pop()
        {
            if (Size == 0)
            {
                throw new InvalidOperationException("Stack is Empty");
            }
            vector.PopBack();
        }
        public void Push(T val)
        {
            vector.PushBack(val);
        }
        public T Top()
        {
            if (Size == 0)
            {
                throw new InvalidOperationException("Stack is Empty");
            }
            return vector[Size - 1];
        }
        public void Empty()
        {
            vector.Clear();
        }
    }
}
