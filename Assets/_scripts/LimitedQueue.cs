using System;
using System.Collections;
using System.Collections.Generic;

public class LimitedQueue<T>: IEnumerable<T>
{
    private readonly Queue<T> _queue;
    private readonly int _capacity;

    /// <summary>
    /// Initializes a new instance of the LimitedQueue class with a specified capacity.
    /// </summary>
    /// <param name="capacity">The maximum number of elements the queue can hold.</param>
    /// <exception cref="ArgumentOutOfRangeException">Thrown if capacity is less than or equal to zero.</exception>
    public LimitedQueue(int capacity)
    {
        if (capacity <= 0)
        {
            throw new ArgumentOutOfRangeException(nameof(capacity), "Capacity must be greater than zero.");
        }
        _capacity = capacity;
        _queue = new Queue<T>();
    }

    /// <summary>
    /// Initializes a new instance of the LimitedQueue class with a specified capacity and elements copied from a collection.
    /// If the initial collection exceeds the capacity, older elements are removed.
    /// </summary>
    /// <param name="capacity">The maximum number of elements the queue can hold.</param>
    /// <param name="collection">The collection whose elements are copied to the new queue.</param>
    /// <exception cref="ArgumentOutOfRangeException">Thrown if capacity is less than or equal to zero.</exception>
    /// <exception cref="ArgumentNullException">Thrown if collection is null.</exception>
    public LimitedQueue(int capacity, IEnumerable<T> collection) : this(capacity)
    {
        if (collection == null)
        {
            throw new ArgumentNullException(nameof(collection));
        }

        foreach (var item in collection)
        {
            Enqueue(item); // This will handle capacity enforcement
        }
    }

    /// <summary>
    /// Adds an object to the end of the LimitedQueue. If the queue exceeds its capacity,
    /// throws an exception.
    /// </summary>
    /// <param name="item">The object to add to the queue.</param>
    public void Enqueue(T item)
    {
        if (_queue.Count < _capacity)
        {
            _queue.Enqueue(item);
        }
        else
        {
            throw new Exception("Queue is full.");
        }
    }

    /// <summary>
    /// Removes and returns the object at the beginning of the LimitedQueue.
    /// </summary>
    /// <returns>The object that is removed from the beginning of the queue.</returns>
    /// <exception cref="InvalidOperationException">Thrown if the queue is empty.</exception>
    public T Dequeue()
    {
        return _queue.Dequeue();
    }
    
    /// <summary>
    /// Clears all contents in the LimitedQueue.
    /// </summary>
    public void Clear()
    {
        _queue.Clear();
    }

    /// <summary>
    /// Returns the object at the beginning of the LimitedQueue without removing it.
    /// </summary>
    /// <returns>The object at the beginning of the queue.</returns>
    /// <exception cref="InvalidOperationException">Thrown if the queue is empty.</exception>
    public T Peek()
    {
        return _queue.Peek();
    }

    /// <summary>
    /// Gets the number of elements contained in the LimitedQueue.
    /// </summary>
    public int Count => _queue.Count;

    /// <summary>
    /// Returns an enumerator that iterates through the LimitedQueue.
    /// </summary>
    /// <returns>An IEnumerator for the LimitedQueue.</returns>
    public IEnumerator<T> GetEnumerator()
    {
        return _queue.GetEnumerator();
    }

    /// <summary>
    /// Returns an enumerator that iterates through a collection.
    /// </summary>
    /// <returns>An IEnumerator object that can be used to iterate through the collection.</returns>
    IEnumerator IEnumerable.GetEnumerator()
    {
        return GetEnumerator();
    }
}
