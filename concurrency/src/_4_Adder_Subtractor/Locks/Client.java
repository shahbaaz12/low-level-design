package _4_Adder_Subtractor.Locks;

import java.util.concurrent.ExecutionException;
import java.util.concurrent.Executors;
import java.util.concurrent.Future;
import java.util.concurrent.locks.ReentrantLock;

public class Client {

    public static void main(String[] args) throws ExecutionException, InterruptedException {
        System.out.println("Start");
        try (var ex = Executors.newFixedThreadPool(2)) {
            var value = new Value();
            var lock = new ReentrantLock();
            value.val = 0;
            var adder = new Adder(value, lock);
            var subtr = new Subtractor(value, lock);

            Future<Void> adderFuture =  ex.submit(adder);
            Future<Void> subtrFuture = ex.submit(subtr);

            adderFuture.get();
            subtrFuture.get();

            System.out.println("Final ans : "+ value.val);
        }
    }
}
