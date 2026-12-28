package com.nhom13.quanlymuontra.data.api;

/** Gắn thế hệ phiên vào yêu cầu OkHttp để {@link TokenAuthenticator} không ghi đè phiên mới. */
final class TheHePhienTag {

    final long theHe;

    TheHePhienTag(long theHe) {
        this.theHe = theHe;
    }
}
