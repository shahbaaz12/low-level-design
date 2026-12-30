package _4_Adder_Subtractor.Basic;

import java.util.concurrent.Callable;

public class Adder implements Callable<Void> {
    private  Value value;

    public Adder(Value value)
    {
        this.value = value;
    }


    @Override
    public Void call() throws Exception {
        for (int i = 0; i <= 100000; i++) {
            this.value.val += i;
            System.out.println("Added from Thread : " + Thread.currentThread().getName());
        }
        return  null;
    }
}
