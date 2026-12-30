# Java concurrency

Start with the threaded merge sort. From this directory, use JDK 21 or later to compile the entry point and its dependencies.

```sh
javac --release 21 -encoding UTF-8 -d out -sourcepath src src/_3_Callable/Client.java
java -cp out _3_Callable.Client
```

The example splits eight numbers into smaller lists, waits for both halves with `Future.get()`, then prints `[1, 2, 3, 5, 6, 7, 8, 9]`. Its fixed pool is sized for this input. For larger inputs, recursive tasks that wait on the same pool can use up all the workers.

| Exercise | Question to explore |
| --- | --- |
| [Runnable](src/_1_Runnable) | In what order do independently started threads print? |
| [Thread pool](src/_2_ThreadPool) | Which tasks reuse a worker? |
| [Callable](src/_3_Callable) | When does each half of the sort become available? |
| [Shared counter](src/_4_Adder_Subtractor) | How do a lock and a synchronized block change the result of concurrent updates? |
| [Producer and consumer](src/_5_Producer_Consumer) | How do two semaphores track free slots and available items? |

The producer and consumer examples run continuously and can print rapidly. Stop them with Ctrl+C.
