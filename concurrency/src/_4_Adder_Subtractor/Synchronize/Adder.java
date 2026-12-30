package _4_Adder_Subtractor.Synchronize;

import java.util.concurrent.Callable;

public class Adder implements Callable<Void> {
    private Value value;

    public Adder(Value value)
    {
        this.value = value;
    }


    @Override
    public Void call() throws Exception {
        for (int i = 0; i <= 100000; i++) {
           synchronized (value){
               this.value.val += i;
           }

        }
        return  null;
    }
}
