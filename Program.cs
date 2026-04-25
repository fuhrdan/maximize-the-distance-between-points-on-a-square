//*****************************************************************************
//** 3464. Maximize the Distance Between Points on a Square         leetcode **
//*****************************************************************************

static int compare_long_long(const void* a, const void* b) {
    long long left = *(const long long*)a;
    long long right = *(const long long*)b;

    if (left < right) {
        return -1;
    }
    if (left > right) {
        return 1;
    }
    return 0;
}

static int lower_bound(long long* positions, int size, long long target) {
    int left = 0;
    int right = size;

    while (left < right) {
        int mid = left + (right - left) / 2;

        if (positions[mid] < target) {
            left = mid + 1;
        } else {
            right = mid;
        }
    }

    return left;
}

static bool can_pick(long long* positions, int size, int side, int k, long long limit) {
    long long perimeter = 4LL * side;

    for (int i = 0; i < size; i++) {
        long long start = positions[i];
        long long last_allowed = start + perimeter - limit;
        long long current = start;
        bool possible = true;

        for (int picked = 1; picked < k; picked++) {
            int next = lower_bound(positions, size, current + limit);

            if (next == size || positions[next] > last_allowed) {
                possible = false;
                break;
            }

            current = positions[next];
        }

        if (possible) {
            return true;
        }
    }

    return false;
}

int maxDistance(int side, int** points, int pointsSize, int* pointsColSize, int k) {
    long long* positions = (long long*)malloc((size_t)pointsSize * sizeof(long long));
    (void)pointsColSize;

    for (int i = 0; i < pointsSize; i++) {
        int x = points[i][0];
        int y = points[i][1];

        if (x == 0) {
            positions[i] = y;
        } else if (y == side) {
            positions[i] = (long long)side + x;
        } else if (x == side) {
            positions[i] = 3LL * side - y;
        } else {
            positions[i] = 4LL * side - x;
        }
    }

    qsort(positions, (size_t)pointsSize, sizeof(long long), compare_long_long);

    int answer = 0;
    long long left = 1;
    long long right = side;

    while (left <= right) {
        long long mid = left + (right - left) / 2;

        if (can_pick(positions, pointsSize, side, k, mid)) {
            answer = (int)mid;
            left = mid + 1;
        } else {
            right = mid - 1;
        }
    }

    free(positions);
    return answer;
}