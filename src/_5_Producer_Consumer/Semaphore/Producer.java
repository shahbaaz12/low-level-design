package _5_Producer_Consumer.Semaphore;

import java.util.concurrent.Semaphore;

public class Producer implements Runnable {
    private Store store;
    private Semaphore producerSp;
    private Semaphore consumerSp;

    public Producer(Store store, Semaphore p, Semaphore c) {
        this.store = store;
        this.consumerSp = c;
        this.producerSp = p;
    }


    @Override
    public void run() {
//        a producer should always keep on producing
        while (true) {
            try {
                producerSp.acquire();
            } catch (InterruptedException e) {
                throw new RuntimeException(e);
            }
            store.addItem(new Object());
            consumerSp.release();
        }
    }
}
