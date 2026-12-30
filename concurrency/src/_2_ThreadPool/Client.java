package _2_ThreadPool;

import _1_Runnable.NumberPrinter;

import java.util.concurrent.Executor;
import java.util.concurrent.Executors;

public class Client {
    public static void main(String[] args) {
        System.out.println("Start");

        //var threadPool =  Executors.newFixedThreadPool(5);
        var threadPool =  Executors.newCachedThreadPool( );
        for(int i = 0; i < 100; i++){
            var np = new NumberPrinter(i);
            threadPool.execute(np);
        }
        System.out.println("End");
    }
}
