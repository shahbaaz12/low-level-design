package _5_Producer_Consumer.Basics;

import java.util.concurrent.Executors;

public class Client {

    public static void main(String[] args) {
        //Create a store of MaxSize X
        var store = new Store(5);

        //Create threads to run the producer and
        // the consumer in parallel
        var ex = Executors.newCachedThreadPool();

        for(int i = 0; i < 6; i++){
            //Create producers that keep adding to the store
            var p = new Producer(store);
            ex.execute(p);
         }

        for(int i = 0; i < 12; i++){
            //Create consumers that keep removing from the store
            var c = new Consumer(store);
            ex.execute(c);
        }

        // No matter how many producers or consumers there are
        // Store is accessible sequentially
        System.out.println("End");

    }
}
