package _5_Producer_Consumer.Semaphore;

import java.util.concurrent.Semaphore;

public class Consumer implements Runnable {
    private Store store;
    private Semaphore producerSp;
    private Semaphore consumerSp;


    public Consumer(Store store, Semaphore p, Semaphore c) {
        this.store = store;
        this.consumerSp = c;
        this.producerSp = p;
    }


    @Override
    public void run() {
        while (true){
            try {
                consumerSp.acquire();
            } catch (InterruptedException e) {
                throw new RuntimeException(e);
            }
            store.removeItem();
            producerSp.release();
        }

    }
}
