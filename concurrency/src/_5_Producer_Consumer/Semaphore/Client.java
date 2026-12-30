package _5_Producer_Consumer.Semaphore;

import java.util.concurrent.Executors;
import java.util.concurrent.Semaphore;

public class Client {

    public static void main(String[] args) {
        //Create a store of MaxSize X
        var store = new Store(5);

        // Create producer and consumer semaphores
        // these will be common across all threads
        Semaphore producerSp = new Semaphore(5);
        Semaphore consumerSp = new Semaphore(0); // cannot consume until produced

        //Create threads to run the producer and
        // the consumer in parallel
        var ex = Executors.newCachedThreadPool();

        for(int i = 0; i < 6; i++){
            //Create producers that keep adding to the store
            var p = new Producer(store, producerSp,consumerSp);
            ex.execute(p);
         }

        for(int i = 0; i < 12; i++){
            //Create consumers that keep removing from the store
            var c = new Consumer(store,producerSp,consumerSp);
            ex.execute(c);
        }

        // No matter how many producers or consumers there are
        // Store is accessible sequentially
        System.out.println("End");

    }
}
