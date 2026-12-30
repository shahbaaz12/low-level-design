package _4_Adder_Subtractor.Locks;

import java.util.concurrent.Callable;
import java.util.concurrent.locks.Lock;

public class Adder implements Callable<Void> {
    private Value value;
    public Lock lock;

    public Adder(Value value, Lock lock)
    {
        this.value = value;
        this.lock = lock;
    }


    @Override
    public Void call() throws Exception {
        for (int i = 0; i <= 100000; i++) {
            lock.lock();
            this.value.val += i;
            lock.unlock();
            System.out.println("Added from Thread : " + Thread.currentThread().getName());
        }
        return  null;
    }
}
