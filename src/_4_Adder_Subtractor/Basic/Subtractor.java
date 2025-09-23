package _4_Adder_Subtractor.Basic;

import java.util.concurrent.Callable;

public class Subtractor implements Callable<Void> {
    private Value value;

    Subtractor(Value x) {
        this.value = x;
    }

    @Override
    public Void call() throws Exception {
        for (int i = 0; i <= 100000; i++) {
            this.value.val -= i;
            System.out.println("Subtr from Thread : " + Thread.currentThread().getName());

        }
        return  null;
    }
}
